using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using GestorPersonal.Features.Expenses;
using GestorPersonal.Features.Incomes;
using GestorPersonal.Features.Search;
using GestorPersonal.Features.Transfers;
using GestorPersonal.Features.Validation;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Accounts;

/// <param name="IsIncome">El dinero entra en la cuenta.</param>
/// <param name="Title">Vacío en las transferencias: las nombra la otra cuenta.</param>
/// <param name="Type">Categoría del gasto o tipo del ingreso. Vacío en las transferencias.</param>
/// <param name="Included">Ya está dentro del total mensual de su tarjeta: no vuelve a restar.</param>
/// <param name="IsTransfer">Va o viene de otra cuenta del usuario: no es un ingreso ni un gasto.</param>
/// <param name="OtherAccountId">La otra cuenta de la transferencia. Null si no está en la aplicación.</param>
public sealed record Movement(
    bool IsIncome, long Id, DateOnly Date, string Title, string? Description, string Type, long Cents, long? CardId, bool Included,
    bool IsTransfer, long? OtherAccountId);

public sealed record MovementPage(List<Movement> Items, int Page, int Pages, int Count);

/// <param name="Q">Palabras y #tipos, igual que en las búsquedas de gastos e ingresos.</param>
/// <param name="Desc">De mayor a menor, o de la Z a la A. De serie, sí.</param>
public sealed record MovementSearch(
    string? Q, int? Year, int? Month, DateOnly? From, DateOnly? To, SearchSort? Sort, bool? Desc, int? Page, int? PageSize) : IValidated
{
    public SearchPeriod Period => new(Year, Month, null, From, To);
    public SearchOrder Order => SearchOrder.From(Sort, Desc);
    public PageRequest Paging => PageRequest.From(Page, PageSize, null);

    public void Validate(RequestErrors errors) => errors.Search(Q, Period, Order, Paging);

    public ExpenseSearch Expenses(long accountId) => new(
        Q, Year, Month, null, null, null, null, null, null, null, accountId, null, null, From, To, null, null, null, null, null);

    public IncomeSearch Incomes(long accountId) => new(Q, Year, Month, null, null, accountId, From, To, null, null, null, null, null);

    public TransferSearch Transfers(long accountId) => new(Q, Period, accountId);
}

/// <summary>Movimientos de una cuenta: lo que entra, lo que sale y sus transferencias, juntos, ordenados y paginados por SQL Server.</summary>
public sealed class AccountMovements(GestorDbContext db, CurrentUser user)
{
    public async Task<MovementPage> SearchAsync(long accountId, MovementSearch search, CancellationToken token)
    {
        var userId = user.Id;
        var accounts = db.Accounts.Where(a => a.UserId == userId);
        var expenses = search.Expenses(accountId).Filter(db.Expenses.Where(e => e.UserId == userId), accounts);
        var incomes = search.Incomes(accountId).Filter(db.Incomes.Where(i => i.UserId == userId), accounts);

        var transfers = search.Transfers(accountId).Filter(db.Transfers.Where(t => t.UserId == userId), accounts);

        var paging = search.Paging;
        var count = await expenses.CountAsync(token) + await incomes.CountAsync(token) + await transfers.CountAsync(token);
        var page = paging.Resolve(count, null);
        var found = expenses
            .Select(e => new { IsIncome = false, e.Id, e.Date, e.Title, e.Description, Type = e.Category, e.Cents, e.CardId, e.Included, IsTransfer = false, OtherAccountId = (long?)null })
            .Concat(incomes.Select(i => new
            {
                IsIncome = true, i.Id, i.Date, i.Title, i.Description, Type = i.Kind, i.Cents, CardId = (long?)null, Included = false,
                IsTransfer = false, OtherAccountId = (long?)null
            }))
            .Concat(transfers.Select(t => new
            {
                IsIncome = t.ToAccountId == accountId, t.Id, t.Date, Title = "", t.Description, Type = "", t.Cents, CardId = (long?)null, Included = false,
                IsTransfer = true, OtherAccountId = t.ToAccountId == accountId ? t.FromAccountId : t.ToAccountId
            }));
        // Lo que sale cuenta como negativo, como se ve en la tabla. Las transferencias no guardan título ni tipo: valen los que muestra la web.
        var items = await search.Order
            .Apply(found, m => m.Date, m => m.IsTransfer ? m.IsIncome ? "Desde" : "A" : m.Title,
                m => m.IsTransfer ? "Entre mis cuentas" : m.Type, m => m.IsIncome ? m.Cents : -m.Cents)
            .ThenByDescending(m => m.IsIncome).ThenBy(m => m.IsTransfer).ThenByDescending(m => m.Id)
            .Skip(page * paging.Size).Take(paging.Size)
            .ToListAsync(token);
        return new(
            [.. items.Select(m => new Movement(m.IsIncome, m.Id, m.Date, m.Title, m.Description, m.Type, m.Cents, m.CardId, m.Included, m.IsTransfer, m.OtherAccountId))],
            page, SearchPage<Movement>.PagesFor(count, paging.Size), count);
    }
}
