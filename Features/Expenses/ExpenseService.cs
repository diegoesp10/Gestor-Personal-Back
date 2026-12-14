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
        .Select(ExpenseResponse.FromExpense)
        .ToListAsync(token);

    public async Task<long> CreateAsync(ExpenseRequest request, CancellationToken token, List<ReceiptDraft>? add = null)
    {
        var expense = request.ToExpense(user.Id, ManualOrigin);
        if (add is not null) expense.Receipts.AddRange(add.Select(r => r.Create()));
        db.Add(expense);
        await db.SaveChangesAsync(token);
        return expense.Id;
    }

    public async Task<bool> UpdateAsync(long id, ExpenseRequest request, CancellationToken token)
    {
        var title = request.Title.Trim();
        var description = request.CleanDescription;
        var accountId = request.AccountId!.Value;
        return await Mine.Where(e => e.Id == id).ExecuteUpdateAsync(set => set
            .SetProperty(e => e.Date, request.Date)
            .SetProperty(e => e.Title, title)
            .SetProperty(e => e.Description, description)
            .SetProperty(e => e.Category, request.Category)
            .SetProperty(e => e.AccountId, accountId)
            .SetProperty(e => e.CardId, request.CardId)
            .SetProperty(e => e.Cents, request.Cents)
            .SetProperty(e => e.Included, request.Included)
            .SetProperty(e => e.Shared, request.Shared), token) == 1;
    }

    public Task<ExpenseReceipt?> GetFileAsync(long id, long receiptId, CancellationToken token) =>
        Mine.Where(e => e.Id == id).SelectMany(e => e.Receipts).AsNoTracking()
            .SingleOrDefaultAsync(r => r.Id == receiptId && r.Url == null, token);

    // El UPDATE comprueba el propietario y bloquea la fila hasta confirmar el conjunto.
    public Task<bool> UpdateWithReceiptsAsync(long id, ReceiptInput input, CancellationToken token) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync(token);
            if (!await UpdateAsync(id, input.Expense, token)) return false;
            var receipts = db.Receipts.Where(r => r.ExpenseId == id);
            var current = await receipts.Select(r => new { r.Id, r.Size }).ToListAsync(token);
            var keep = current.Where(r => !input.Remove.Contains(r.Id)).ToList();
            if (current.Count - keep.Count != input.Remove.Length ||
                keep.Count + input.Add.Count > ReceiptInput.Limit ||
                keep.Sum(r => r.Size) + input.Add.Sum(r => r.Bytes?.Length ?? 0) > ReceiptInput.TotalLimit)
                throw new InvalidDataException();
            if (input.Remove.Length > 0)
                await receipts.Where(r => input.Remove.Contains(r.Id)).ExecuteDeleteAsync(token);
            db.Receipts.AddRange(input.Add.Select(r => r.Create(id)));
            await db.SaveChangesAsync(token);
            await tx.CommitAsync(token);
            return true;
        });

    public async Task<bool> DeleteAsync(long id, CancellationToken token)
        => await Mine.Where(e => e.Id == id).ExecuteDeleteAsync(token) == 1;
}
