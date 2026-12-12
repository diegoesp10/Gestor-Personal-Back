using GestorPersonal.Data;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Expenses;

public sealed class ExpenseService(GestorDbContext db)
{
    private const string ManualOrigin = "Manual";

    public Task<List<ExpenseResponse>> ListAsync(CancellationToken token) => db.Expenses
        .OrderByDescending(e => e.Date).ThenByDescending(e => e.Id)
        .Select(e => new ExpenseResponse(e.Id, e.Date, e.Title, e.Category, e.Cents, e.Included, e.Origin))
        .ToListAsync(token);

    public async Task<long> CreateAsync(ExpenseRequest request, CancellationToken token)
    {
        var expense = request.ToExpense(ManualOrigin);
        db.Add(expense);
        await db.SaveChangesAsync(token);
        return expense.Id;
    }

    public async Task<bool> UpdateAsync(long id, ExpenseRequest request, CancellationToken token)
    {
        var title = request.Title.Trim();
        return await db.Expenses.Where(e => e.Id == id).ExecuteUpdateAsync(set => set
            .SetProperty(e => e.Date, request.Date)
            .SetProperty(e => e.Title, title)
            .SetProperty(e => e.Category, request.Category)
            .SetProperty(e => e.Cents, request.Cents)
            .SetProperty(e => e.Included, request.Included), token) == 1;
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken token)
        => await db.Expenses.Where(e => e.Id == id).ExecuteDeleteAsync(token) == 1;
}
