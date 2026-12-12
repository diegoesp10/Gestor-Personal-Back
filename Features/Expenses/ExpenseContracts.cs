using GestorPersonal.Domain;

namespace GestorPersonal.Features.Expenses;

public sealed record ExpenseRequest(
    DateOnly Date, string Title, string Category, long Cents, bool Included, bool Shared = false,
    string? Description = null, long? PaymentMethodId = null)
{
    public string? CleanDescription => string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();

    public bool IsValid() => Date.Year is >= 1900 and <= 2100
        && Title?.Trim().Length is > 0 and <= 100
        && CleanDescription is null or { Length: <= 300 }
        && ExpenseCategories.IsValid(Category)
        && Cents is > 0 and <= 999_999_999
        && (!Included || Category != ExpenseCategories.Card);

    public Expense ToExpense(long userId, string origin) => new()
    {
        UserId = userId, Date = Date, Title = Title.Trim(), Description = CleanDescription, Category = Category,
        PaymentMethodId = PaymentMethodId, Cents = Cents, Included = Included, Shared = Shared, Origin = origin
    };
}

public sealed record ExpenseResponse(
    long Id, DateOnly Date, string Title, string? Description, string Category, long? PaymentMethodId,
    long Cents, bool Included, bool Shared, string Origin);

public sealed record ExpenseCreated(long Id);
