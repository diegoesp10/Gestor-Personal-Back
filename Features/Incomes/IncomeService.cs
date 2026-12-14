using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using GestorPersonal.Features.Search;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Incomes;

public sealed class IncomeService(GestorDbContext db, CurrentUser user)
{
    // Única puerta a la tabla: nadie puede leer, editar ni borrar ingresos de otro usuario.
    private IQueryable<Income> Mine
    {
        get
        {
            var userId = user.Id;
            return db.Incomes.Where(i => i.UserId == userId);
        }
    }

    private IQueryable<Account> Accounts
    {
        get
        {
            var userId = user.Id;
            return db.Accounts.Where(a => a.UserId == userId);
        }
    }

    public Task<List<IncomeResponse>> ListAsync(CancellationToken token) => Mine
        .OrderByDescending(i => i.Date).ThenByDescending(i => i.Id)
        .Select(IncomeResponse.FromIncome)
        .ToListAsync(token);

    /// <summary>Búsqueda paginada: SQL Server filtra, ordena y suma, y solo viaja la página pedida.</summary>
    public async Task<SearchPage<IncomeResponse>> SearchAsync(IncomeSearch search, CancellationToken token)
    {
        var found = search.Filter(Mine, Accounts);
        var ordered = search.Order.Apply(found, i => i.Date, i => i.Title, i => i.Kind, i => i.Cents).ThenByDescending(i => i.Id);
        var paging = search.Paging;
        var sum = await found.GroupBy(_ => 1).Select(g => new { Count = g.Count(), Cents = g.Sum(i => i.Cents) }).SingleOrDefaultAsync(token);
        var count = sum?.Count ?? 0;
        var page = paging.Resolve(count, await ordered.Select(i => i.Id).PositionAsync(paging.Around, token));
        var items = await ordered
            .Skip(page * paging.Size).Take(paging.Size)
            .Select(IncomeResponse.FromIncome)
            .ToListAsync(token);
        return new(items, page, SearchPage<IncomeResponse>.PagesFor(count, paging.Size), count, sum?.Cents ?? 0);
    }

    public async Task<long> CreateAsync(IncomeRequest request, CancellationToken token)
    {
        var income = new Income
        {
            UserId = user.Id, Date = request.Date, Kind = request.Kind!, Title = request.Title!.Trim(),
            Description = request.CleanDescription, Cents = request.Cents, AccountId = request.AccountId
        };
        db.Add(income);
        await db.SaveChangesAsync(token);
        return income.Id;
    }

    public async Task<bool> UpdateAsync(long id, IncomeRequest request, CancellationToken token)
    {
        var title = request.Title!.Trim();
        var description = request.CleanDescription;
        return await Mine.Where(i => i.Id == id).ExecuteUpdateAsync(set => set
            .SetProperty(i => i.Date, request.Date)
            .SetProperty(i => i.Kind, request.Kind!)
            .SetProperty(i => i.Title, title)
            .SetProperty(i => i.Description, description)
            .SetProperty(i => i.Cents, request.Cents)
            .SetProperty(i => i.AccountId, request.AccountId), token) == 1;
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken token) =>
        await Mine.Where(i => i.Id == id).ExecuteDeleteAsync(token) == 1;
}
