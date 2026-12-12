using GestorPersonal.Domain;

namespace GestorPersonal.Features.Expenses;

public sealed record ExpenseRequest(
    DateOnly Date, string Title, string Category, long Cents, bool Included, string? Description = null, long? CardId = null)
{
    public string? CleanDescription => string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();

    public bool IsValid() => Date.Year is >= 1900 and <= 2100
        && Title?.Trim().Length is > 0 and <= 100
        && CleanDescription is null or { Length: <= 300 }
        && ExpenseCategories.IsValid(Category)
        && Cents is > 0 and <= 999_999_999
        && (!Included || Category != ExpenseCategories.Card)
        && (CardId is null || Category == ExpenseCategories.Card);

    public Expense ToExpense(long userId, string origin) => new()
    {
        UserId = userId, Date = Date, Title = Title.Trim(), Description = CleanDescription, Category = Category,
        CardId = CardId, Cents = Cents, Included = Included, Origin = origin
    };
}

public sealed record ExpenseResponse(
    long Id, DateOnly Date, string Title, string? Description, string Category, long? CardId, long Cents, bool Included, string Origin);

public sealed record ExpenseCreated(long Id);
