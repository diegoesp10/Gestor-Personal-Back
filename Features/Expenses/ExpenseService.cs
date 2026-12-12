using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Expenses;

public sealed class ExpenseService(GestorDbContext db, CurrentUser user)
{
    private const string ManualOrigin = "Manual";

    // Única puerta a la tabla: nadie puede leer, editar ni borrar gastos de otro usuario.
    private IQueryable<Expense> Mine
    {
        get
        {
            var userId = user.Id;
            return db.Expenses.Where(e => e.UserId == userId);
        }
    }

    public Task<List<ExpenseResponse>> ListAsync(CancellationToken token) => Mine
        .OrderByDescending(e => e.Date).ThenByDescending(e => e.Id)
        .Select(e => new ExpenseResponse(
            e.Id, e.Date, e.Title, e.Description, e.Category, e.PaymentMethodId, e.Cents, e.Included, e.Shared, e.Origin))
        .ToListAsync(token);

    public async Task<long> CreateAsync(ExpenseRequest request, CancellationToken token)
    {
        var expense = request.ToExpense(user.Id, ManualOrigin);
        db.Add(expense);
        await db.SaveChangesAsync(token);
        return expense.Id;
    }

    public async Task<bool> UpdateAsync(long id, ExpenseRequest request, CancellationToken token)
    {
        var title = request.Title.Trim();
        var description = request.CleanDescription;
        return await Mine.Where(e => e.Id == id).ExecuteUpdateAsync(set => set
            .SetProperty(e => e.Date, request.Date)
            .SetProperty(e => e.Title, title)
            .SetProperty(e => e.Description, description)
            .SetProperty(e => e.Category, request.Category)
            .SetProperty(e => e.PaymentMethodId, request.PaymentMethodId)
            .SetProperty(e => e.Cents, request.Cents)
            .SetProperty(e => e.Included, request.Included)
            .SetProperty(e => e.Shared, request.Shared), token) == 1;
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken token)
        => await Mine.Where(e => e.Id == id).ExecuteDeleteAsync(token) == 1;
}
