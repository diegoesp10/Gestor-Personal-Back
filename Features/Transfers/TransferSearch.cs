using System.Globalization;
using GestorPersonal.Domain;
using GestorPersonal.Features.Search;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Transfers;

/// <param name="Q">Palabras y #tipos. El tipo es <c>#transferencia</c>.</param>
/// <param name="AccountId">Cuenta de la que sale o a la que llega.</param>
public sealed record TransferSearch(string? Q, SearchPeriod Period, long AccountId)
{
    private const string TypeName = "Transferencia";

    /// <param name="accounts">Las cuentas del usuario, para buscar por el nombre o las cifras de la otra cuenta.</param>
    public IQueryable<Transfer> Filter(IQueryable<Transfer> transfers, IQueryable<Account> accounts)
    {
        var account = AccountId;
        transfers = transfers.Where(t => t.FromAccountId == account || t.ToAccountId == account);
        transfers = Period.Filter(transfers, t => t.Date);

        var text = SearchText.Parse(Q);
        if (text.Tags.Length > 0 && !text.Tags.Any(t => Matches(t, CultureInfo.InvariantCulture.CompareInfo.IsPrefix)))
            return transfers.Where(_ => false);
        foreach (var word in text.Words)
        {
            if (Matches(word, (name, value, options) => CultureInfo.InvariantCulture.CompareInfo.IndexOf(name, value, options) >= 0)) continue;
            var pattern = SearchText.Containing(word);
            var cents = SearchText.Amount(word);
            var date = SearchDate.Parse(word);
            var (isDate, onDay, inMonth, inYear) = (date is not null, date?.Day, date?.Month, date?.Year);
            transfers = transfers.Where(t => t.Cents == cents
                || (isDate && t.Date.Month == inMonth && (onDay == null || t.Date.Day == onDay) && (inYear == null || t.Date.Year == inYear))
                || EF.Functions.Like(EF.Functions.Collate(t.Description!, SearchText.Collation), pattern, SearchText.Escape)
                || accounts.Any(a => (a.Id == t.FromAccountId || a.Id == t.ToAccountId)
                    && (EF.Functions.Like(EF.Functions.Collate(a.Name, SearchText.Collation), pattern, SearchText.Escape)
                        || EF.Functions.Like(a.LastDigits!, pattern, SearchText.Escape))));
        }
        return transfers;
    }

    private static bool Matches(string text, Func<string, string, CompareOptions, bool> compare) =>
        compare(TypeName, text, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
}
