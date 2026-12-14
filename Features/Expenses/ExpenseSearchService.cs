using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using GestorPersonal.Features.Search;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Expenses;

/// <summary>Búsqueda paginada: SQL Server filtra, ordena y suma, y solo viaja la página pedida.</summary>
public sealed class ExpenseSearchService(GestorDbContext db, CurrentUser user)
{
    private sealed record Total(long Id, DateOnly Date, long AccountId, long? CardId, long Cents);
    private sealed record DaySum(DateOnly Date, int Count, long Cents);

    public async Task<SearchPage<ExpenseFound>> SearchAsync(ExpenseSearch search, CancellationToken token)
    {
        var found = Find(search);
        var ordered = search.Order.Apply(found, e => e.Date, e => e.Title, e => e.Category, e => e.Cents).ThenByDescending(e => e.Id);
        var days = await SumByDayAsync(found, token);
        var count = days.Sum(d => d.Count);
        var paging = search.Paging;
        var page = paging.Resolve(count, await ordered.Select(e => e.Id).PositionAsync(paging.Around, token));

        var items = await ordered
            .Skip(page * paging.Size).Take(paging.Size)
            .Select(ExpenseResponse.FromExpense)
            .ToListAsync(token);
        var detailed = await DetailedAsync(token);
        return new(
            [.. items.Select(e => ExpenseFound.From(e, detailed.GetValueOrDefault(e.Id)))],
            page, SearchPage<ExpenseFound>.PagesFor(count, paging.Size), count, days.Sum(d => d.Cents));
    }

    public async Task<SearchPage<ExpenseGroup>> GroupAsync(ExpenseSearch search, ExpenseGrouping grouping, CancellationToken token)
    {
        var found = Find(search);
        var days = await SumByDayAsync(found, token);
        var groups = Sort(days.GroupBy(d => grouping.KeyOf(d.Date))
            .Select(g => new ExpenseGroup(g.Key, g.Sum(d => d.Count), g.Sum(d => d.Cents))), search.Order);

        var paging = search.Paging;
        int? position = null;
        if (paging.Around is { } id && await found.Where(e => e.Id == id).Select(e => (DateOnly?)e.Date).SingleOrDefaultAsync(token) is { } date)
            position = groups.FindIndex(g => g.Key == grouping.KeyOf(date));
        var page = paging.Resolve(groups.Count, position);
        return new(
            groups.GetRange(page * paging.Size, Math.Min(paging.Size, groups.Count - page * paging.Size)),
            page, SearchPage<ExpenseGroup>.PagesFor(groups.Count, paging.Size),
            days.Sum(d => d.Count), days.Sum(d => d.Cents));
    }

    /// <summary>Los grupos se ordenan por fecha o importe. El concepto y la categoría solo ordenan lo que hay dentro de cada uno.</summary>
    private static List<ExpenseGroup> Sort(IEnumerable<ExpenseGroup> groups, SearchOrder order)
    {
        var recent = groups.OrderByDescending(g => g.Key, StringComparer.Ordinal);
        return [.. order switch
        {
            { By: SearchSort.Amount, Descending: true } => recent.OrderByDescending(g => g.Cents),
            { By: SearchSort.Amount } => recent.OrderBy(g => g.Cents),
            { By: SearchSort.Date, Descending: false } => recent.Reverse(),
            _ => recent
        }];
    }

    private IQueryable<Expense> Mine
    {
        get
        {
            var userId = user.Id;
            return db.Expenses.Where(e => e.UserId == userId);
        }
    }

    private IQueryable<Expense> Find(ExpenseSearch search)
    {
        var userId = user.Id;
        return search.Filter(Mine, db.Accounts.Where(a => a.UserId == userId));
    }

    /// <summary>Movimientos y sumas de cada día, sin contar dos veces lo que detalla un total de tarjeta.</summary>
    private async Task<List<DaySum>> SumByDayAsync(IQueryable<Expense> found, CancellationToken token)
    {
        var days = await found.GroupBy(e => e.Date)
            .Select(g => new DaySum(g.Key, g.Count(), g.Sum(e => e.Cents)))
            .ToListAsync(token);

        var detailed = await DetailedAsync(token);
        if (detailed.Count == 0) return days;
        var totals = await Totals(found).ToListAsync(token);
        var adjust = totals.Where(t => detailed.ContainsKey(t.Id)).ToLookup(t => t.Date);
        return [.. days.Select(d => adjust[d.Date].Aggregate(d, (day, t) => day with { Cents = day.Cents - detailed[t.Id] }))];
    }

    private static IQueryable<Total> Totals(IQueryable<Expense> expenses) => expenses
        .Where(e => e.Category == ExpenseCategories.Card)
        .OrderByDescending(e => e.Date).ThenByDescending(e => e.Id)
        .Select(e => new Total(e.Id, e.Date, e.AccountId, e.CardId, e.Cents));

    private Dictionary<long, long>? _detailed;

    /// <summary>
    /// Lo que ya detallan otros gastos de cada total de tarjeta: los incluidos, con la misma tarjeta, o la misma cuenta si no hay tarjeta, y mes.
    /// Mira todos los gastos del usuario, no solo los encontrados. Es la misma regla que aplica la web a sus gráficas.
    /// </summary>
    private async Task<Dictionary<long, long>> DetailedAsync(CancellationToken token)
    {
        if (_detailed is not null) return _detailed;
        var pending = await Mine.Where(e => e.Included && e.Category != ExpenseCategories.Fuel)
            .GroupBy(e => new { e.AccountId, e.CardId, e.Date.Year, e.Date.Month })
            .Select(g => new { g.Key, Cents = g.Sum(e => e.Cents) })
            .ToDictionaryAsync(g => (g.Key.AccountId, g.Key.CardId, g.Key.Year, g.Key.Month), g => g.Cents, token);

        var detailed = new Dictionary<long, long>();
        if (pending.Count == 0) return _detailed = detailed;
        foreach (var total in await Totals(Mine).ToListAsync(token))
        {
            var key = (total.AccountId, total.CardId, total.Date.Year, total.Date.Month);
            var part = Math.Min(total.Cents, pending.GetValueOrDefault(key));
            if (part == 0) continue;
            pending[key] -= part;
            detailed[total.Id] = part;
        }
        return _detailed = detailed;
    }
}
