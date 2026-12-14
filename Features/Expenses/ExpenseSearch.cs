using GestorPersonal.Domain;
using GestorPersonal.Features.Search;
using GestorPersonal.Features.Validation;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Expenses;

/// <summary>Filtros de la tabla de gastos. Los que faltan no filtran.</summary>
/// <param name="Q">Palabras y #tipos.</param>
/// <param name="Categories">Categorías de la sección abierta.</param>
/// <param name="Exclude">Categorías que no salen en la sección abierta.</param>
/// <param name="Category">Categoría elegida en el desplegable.</param>
/// <param name="Included">Solo los que detallan el total de una tarjeta.</param>
/// <param name="Receipts">Solo los que tienen tickets.</param>
/// <param name="AccountId">Cuenta de la que salen, también con sus tarjetas.</param>
/// <param name="WithCard">Solo los pagados con tarjeta o, si es falso, solo los demás.</param>
/// <param name="Desc">De mayor a menor, o de la Z a la A. De serie, sí.</param>
public sealed record ExpenseSearch(
    string? Q, int? Year, int? Month, int? Day, string[]? Categories, string[]? Exclude, string? Category,
    bool? Shared, bool? Included, bool? Receipts, long? AccountId, long? CardId, bool? WithCard, DateOnly? From, DateOnly? To, SearchSort? Sort, bool? Desc, int? Page, int? PageSize, long? Around) : IValidated
{
    public SearchPeriod Period => new(Year, Month, Day, From, To);
    public SearchOrder Order => SearchOrder.From(Sort, Desc);
    public PageRequest Paging => PageRequest.From(Page, PageSize, Around);

    public void Validate(RequestErrors errors) => errors.Search(Q, Period, Order, Paging, Categories, Exclude);

    /// <param name="accounts">Las cuentas del usuario con sus tarjetas, para buscar por su nombre o sus cifras.</param>
    public IQueryable<Expense> Filter(IQueryable<Expense> expenses, IQueryable<Account> accounts)
    {
        expenses = Period.Filter(expenses, e => e.Date);
        if (Categories is { Length: > 0 } categories) expenses = expenses.Where(e => categories.Contains(e.Category));
        if (Exclude is { Length: > 0 } exclude) expenses = expenses.Where(e => !exclude.Contains(e.Category));
        if (Category is { } category) expenses = expenses.Where(e => e.Category == category);
        if (Shared is { } shared) expenses = expenses.Where(e => e.Shared == shared);
        if (Included is { } included) expenses = expenses.Where(e => e.Included == included);
        if (Receipts is { } receipts) expenses = expenses.Where(e => e.Receipts.Any() == receipts);
        if (AccountId is { } account) expenses = expenses.Where(e => e.AccountId == account);
        if (CardId is { } card) expenses = expenses.Where(e => e.CardId == card);
        if (WithCard is { } withCard) expenses = expenses.Where(e => e.CardId != null == withCard);

        var text = SearchText.Parse(Q);
        // «#compartidos» no es un tipo: se suma a los demás hashtags en lugar de ser una alternativa.
        var types = text.Tags.Where(t => !IsSharedTag(t)).ToArray();
        if (types.Length < text.Tags.Length) expenses = expenses.Where(e => e.Shared);
        if (types.Length > 0)
        {
            var patterns = types.Select(SearchText.StartingWith).SelectMany(p => new[] { p, CustomCategory.For(p) }).ToArray();
            expenses = expenses.Where(e => patterns.Any(p =>
                EF.Functions.Like(EF.Functions.Collate(e.Category, SearchText.Collation), p, SearchText.Escape)));
        }
        foreach (var word in text.Words)
        {
            var pattern = SearchText.Containing(word);
            var cents = SearchText.Amount(word);
            var date = SearchDate.Parse(word);
            var (isDate, onDay, inMonth, inYear) = (date is not null, date?.Day, date?.Month, date?.Year);
            expenses = expenses.Where(e => e.Cents == cents
                || (isDate && e.Date.Month == inMonth && (onDay == null || e.Date.Day == onDay) && (inYear == null || e.Date.Year == inYear))
                || EF.Functions.Like(EF.Functions.Collate(e.Title, SearchText.Collation), pattern, SearchText.Escape)
                || EF.Functions.Like(EF.Functions.Collate(e.Description!, SearchText.Collation), pattern, SearchText.Escape)
                || EF.Functions.Like(EF.Functions.Collate(e.Category, SearchText.Collation), pattern, SearchText.Escape)
                || EF.Functions.Like(EF.Functions.Collate(e.Refuel!.Station, SearchText.Collation), pattern, SearchText.Escape)
                || accounts.Any(a => a.Id == e.AccountId
                    && (EF.Functions.Like(EF.Functions.Collate(a.Name, SearchText.Collation), pattern, SearchText.Escape)
                        || EF.Functions.Like(a.LastDigits!, pattern, SearchText.Escape)
                        || a.Cards.Any(c => c.Id == e.CardId
                            && (EF.Functions.Like(EF.Functions.Collate(c.Name, SearchText.Collation), pattern, SearchText.Escape)
                                || EF.Functions.Like(c.LastDigits!, pattern, SearchText.Escape))))));
        }
        return expenses;
    }

    private const string SharedTag = "compartidos";

    /// <summary>Basta con el principio, como en los tipos, sin confundirse con «#comida».</summary>
    private static bool IsSharedTag(string tag) => tag.Length >= "compa".Length && SharedTag.StartsWith(tag, StringComparison.OrdinalIgnoreCase);
}

/// <param name="Detailed">En un total de tarjeta, la parte que ya detallan otros gastos: no suma otra vez.</param>
public sealed record ExpenseFound(
    long Id, DateOnly Date, string Title, string? Description, string Category, long AccountId, long? CardId,
    long Cents, bool Included, bool Shared, string Origin, List<ReceiptInfo> Receipts, RefuelInfo? Refuel, long Detailed)
{
    public static ExpenseFound From(ExpenseResponse e, long detailed) => new(
        e.Id, e.Date, e.Title, e.Description, e.Category, e.AccountId, e.CardId, e.Cents, e.Included, e.Shared, e.Origin,
        e.Receipts, e.Refuel, detailed);
}

/// <param name="Key">Principio de la fecha: AAAA, AAAA-MM o AAAA-MM-DD.</param>
public sealed record ExpenseGroup(string Key, int Count, long Cents);
