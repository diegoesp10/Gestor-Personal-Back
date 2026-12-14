using GestorPersonal.Domain;
using GestorPersonal.Features.Search;
using GestorPersonal.Features.Validation;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Incomes;

/// <param name="Q">Palabras y #tipos.</param>
/// <param name="Kinds">Tipos de la sección abierta. Sin ellos, todos.</param>
/// <param name="Exclude">Tipos que no salen en la sección abierta.</param>
/// <param name="AccountId">Cuenta en la que entró.</param>
/// <param name="Desc">De mayor a menor, o de la Z a la A. De serie, sí.</param>
public sealed record IncomeSearch(
    string? Q, int? Year, int? Month, string[]? Kinds, string[]? Exclude, long? AccountId, DateOnly? From, DateOnly? To, SearchSort? Sort, bool? Desc, int? Page, int? PageSize, long? Around) : IValidated
{
    public SearchPeriod Period => new(Year, Month, null, From, To);
    public SearchOrder Order => SearchOrder.From(Sort, Desc);
    public PageRequest Paging => PageRequest.From(Page, PageSize, Around);

    public void Validate(RequestErrors errors) => errors.Search(Q, Period, Order, Paging, Kinds, Exclude);

    /// <param name="accounts">Las cuentas del usuario, para buscar por su nombre o sus cifras.</param>
    public IQueryable<Income> Filter(IQueryable<Income> incomes, IQueryable<Account> accounts)
    {
        incomes = Period.Filter(incomes, i => i.Date);
        if (Kinds is { Length: > 0 } kinds) incomes = incomes.Where(i => kinds.Contains(i.Kind));
        if (Exclude is { Length: > 0 } exclude) incomes = incomes.Where(i => !exclude.Contains(i.Kind));
        if (AccountId is { } account) incomes = incomes.Where(i => i.AccountId == account);

        var text = SearchText.Parse(Q);
        if (text.Tags.Length > 0)
        {
            var known = text.Tags.SelectMany(IncomeKinds.StartingWith).ToArray();
            var custom = text.Tags.Select(t => CustomCategory.For(SearchText.StartingWith(t))).ToArray();
            incomes = incomes.Where(i => known.Contains(i.Kind)
                || custom.Any(p => EF.Functions.Like(EF.Functions.Collate(i.Kind, SearchText.Collation), p, SearchText.Escape)));
        }
        foreach (var word in text.Words)
        {
            var pattern = SearchText.Containing(word);
            var known = IncomeKinds.Containing(word).ToArray();
            var cents = SearchText.Amount(word);
            var date = SearchDate.Parse(word);
            var (isDate, onDay, inMonth, inYear) = (date is not null, date?.Day, date?.Month, date?.Year);
            incomes = incomes.Where(i => known.Contains(i.Kind) || i.Cents == cents
                || (isDate && i.Date.Month == inMonth && (onDay == null || i.Date.Day == onDay) && (inYear == null || i.Date.Year == inYear))
                || EF.Functions.Like(EF.Functions.Collate(i.Title, SearchText.Collation), pattern, SearchText.Escape)
                || EF.Functions.Like(EF.Functions.Collate(i.Description!, SearchText.Collation), pattern, SearchText.Escape)
                || (i.Kind.StartsWith(CustomCategory.Prefix)
                    && EF.Functions.Like(EF.Functions.Collate(i.Kind, SearchText.Collation), pattern, SearchText.Escape))
                || accounts.Any(a => a.Id == i.AccountId
                    && (EF.Functions.Like(EF.Functions.Collate(a.Name, SearchText.Collation), pattern, SearchText.Escape)
                        || EF.Functions.Like(a.LastDigits!, pattern, SearchText.Escape))));
        }
        return incomes;
    }
}
