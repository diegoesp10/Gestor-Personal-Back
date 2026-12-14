using System.Linq.Expressions;
using GestorPersonal.Domain;
using GestorPersonal.Features.Validation;

namespace GestorPersonal.Features.Expenses;

/// <param name="AccountId">Cuenta de la que sale. Con tarjeta no hace falta: es la suya.</param>
/// <param name="CardId">Tarjeta con la que se pagó, si la hay.</param>
public sealed record ExpenseRequest(
    DateOnly Date, string Title, string Category, long Cents, long? AccountId = null, long? CardId = null, bool Included = false,
    bool Shared = false, string? Description = null) : IValidated
{
    public string? CleanDescription => string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();

    public void Validate(RequestErrors errors)
    {
        errors.Title(Title);
        errors.Movement(Date, Cents, CleanDescription);
        errors.Require(ExpenseCategories.IsValid(Category), "category", "La categoría no es válida.");
        errors.Require(!Included || Category != ExpenseCategories.Card, "included", "El total de una tarjeta no puede formar parte de otro total.");
    }

    public Expense ToExpense(Guid userId, string origin) => new()
    {
        UserId = userId, Date = Date, Title = Title.Trim(), Description = CleanDescription, Category = Category,
        AccountId = AccountId!.Value, CardId = CardId, Cents = Cents, Included = Included, Shared = Shared, Origin = origin
    };
}

public sealed record ExpenseResponse(
    long Id, DateOnly Date, string Title, string? Description, string Category, long AccountId, long? CardId,
    long Cents, bool Included, bool Shared, string Origin, List<ReceiptInfo> Receipts,
    RefuelInfo? Refuel)
{
    public static readonly Expression<Func<Expense, ExpenseResponse>> FromExpense = e => new ExpenseResponse(
        e.Id, e.Date, e.Title, e.Description, e.Category, e.AccountId, e.CardId, e.Cents, e.Included, e.Shared, e.Origin,
        e.Receipts.OrderBy(r => r.Id).Select(r => new ReceiptInfo(r.Id, r.Name, r.Url, r.ContentType, r.Size)).ToList(),
        e.Refuel == null ? null : new RefuelInfo(e.Refuel.Time, e.Refuel.Station, e.Refuel.SavedCents, e.Refuel.EarnedCents));
}

/// <param name="SavedCents">Descuento ya aplicado a lo pagado.</param>
/// <param name="EarnedCents">Saldo generado para próximos repostajes.</param>
public sealed record RefuelInfo(TimeOnly Time, string Station, long SavedCents, long EarnedCents);

public sealed record ExpenseCreated(long Id);
