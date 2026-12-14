using System.Data;
using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using GestorPersonal.Features.Cards;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Accounts;

public enum AccountChange { Done, NotFound, DuplicateName, InUse, NoBalance }

public sealed class AccountService(GestorDbContext db, CurrentUser user, AccountFlows flows)
{
    // Única puerta a la tabla: nadie puede leer, usar ni cambiar cuentas de otro usuario.
    private IQueryable<Account> Mine
    {
        get
        {
            var userId = user.Id;
            return db.Accounts.Where(a => a.UserId == userId);
        }
    }

    /// <summary>Cuentas con sus tarjetas y su saldo: primero los bancos, después el efectivo y los monederos.</summary>
    public async Task<List<AccountResponse>> ListAsync(CancellationToken token)
    {
        var accounts = await Mine.AsNoTracking().Include(a => a.Cards.OrderBy(c => c.Name)).OrderBy(a => a.Name).ToListAsync(token);
        var moved = await flows.ReadAsync(token);
        return [.. accounts.OrderBy(a => a.Kind).Select(a =>
        {
            var flow = moved.GetValueOrDefault(a.Id);
            return new AccountResponse(a.Id, a.Kind, a.Name, a.LastDigits, flow.In, flow.Out,
                a.Kind == AccountKind.Wallet ? null : a.OpeningCents + flow.Net, flow.Incomes, flow.Expenses, flow.TransfersIn, flow.TransfersOut,
                [.. a.Cards.Select(CardResponse.From)]);
        })];
    }

    public Task<bool> ExistsAsync(long id, CancellationToken token) => Mine.AnyAsync(a => a.Id == id, token);

    /// <summary>Crea una cuenta. Devuelve null si el nombre ya existe.</summary>
    public async Task<long?> CreateAsync(AccountRequest request, CancellationToken token)
    {
        var account = new Account
        {
            UserId = user.Id, Kind = request.Kind, Name = request.Name!.Trim(), LastDigits = request.LastDigits
        };
        db.Add(account);
        return await db.TrySaveAsync(token) ? account.Id : null;
    }

    public async Task<AccountChange> UpdateAsync(long id, AccountRequest request, CancellationToken token)
    {
        if (await Mine.SingleOrDefaultAsync(a => a.Id == id, token) is not { } account) return AccountChange.NotFound;
        account.Kind = request.Kind;
        account.Name = request.Name!.Trim();
        account.LastDigits = request.LastDigits;
        if (account.Kind == AccountKind.Wallet) account.OpeningCents = null;
        return await db.TrySaveAsync(token) ? AccountChange.Done : AccountChange.DuplicateName;
    }

    /// <summary>Guarda el dinero que hay ahora en la cuenta. A partir de ahí, cada movimiento que se apunte lo suma o lo resta.</summary>
    public async Task<AccountChange> SetBalanceAsync(long id, long? cents, CancellationToken token)
    {
        if (await Mine.SingleOrDefaultAsync(a => a.Id == id, token) is not { } account) return AccountChange.NotFound;
        if (account.Kind == AccountKind.Wallet) return AccountChange.NoBalance;
        account.OpeningCents = cents - (await flows.ReadAsync(token)).GetValueOrDefault(id).Net;
        await db.SaveChangesAsync(token);
        return AccountChange.Done;
    }

    /// <summary>
    /// Elimina una cuenta. Ningún movimiento ni tarjeta puede quedarse sin ella: si tiene, hay que indicar a cuál pasan, y con ellos pasa su saldo.
    /// </summary>
    public async Task<AccountChange> DeleteAsync(long id, long? moveTo, CancellationToken token)
    {
        if (moveTo == id) return AccountChange.NotFound;

        // EnableRetryOnFailure exige que la transacción entera se pueda repetir.
        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
            if (await Mine.SingleOrDefaultAsync(a => a.Id == id, token) is not { } account) return AccountChange.NotFound;

            if (moveTo is { } target)
            {
                if (await Mine.SingleOrDefaultAsync(a => a.Id == target, token) is not { } destination) return AccountChange.NotFound;
                var balance = account.OpeningCents + (await flows.ReadAsync(token)).GetValueOrDefault(id).Net;
                await flows.KeepBalancesAsync(async () =>
                {
                    await ExpensesOf(id).ExecuteUpdateAsync(set => set.SetProperty(e => e.AccountId, target), token);
                    await IncomesOf(id).ExecuteUpdateAsync(set => set.SetProperty(i => i.AccountId, target), token);
                    // Lo que iba de una a otra deja de ser una transferencia.
                    await TransfersOf(id).Where(t => t.FromAccountId == target || t.ToAccountId == target).ExecuteDeleteAsync(token);
                    await TransfersOf(id).Where(t => t.FromAccountId == id).ExecuteUpdateAsync(set => set.SetProperty(t => t.FromAccountId, target), token);
                    await TransfersOf(id).ExecuteUpdateAsync(set => set.SetProperty(t => t.ToAccountId, target), token);
                    await CardsOf(id).ExecuteUpdateAsync(set => set.SetProperty(c => c.AccountId, target), token);
                }, token);
                destination.OpeningCents += balance ?? 0;
                await db.SaveChangesAsync(token);
            }
            else if (await ExpensesOf(id).AnyAsync(token) || await IncomesOf(id).AnyAsync(token)
                || await TransfersOf(id).AnyAsync(token) || await CardsOf(id).AnyAsync(token))
                return AccountChange.InUse;

            await Mine.Where(a => a.Id == id).ExecuteDeleteAsync(token);
            await transaction.CommitAsync(token);
            return AccountChange.Done;
        });
    }

    private IQueryable<Expense> ExpensesOf(long id) => db.Expenses.Where(e => e.AccountId == id);
    private IQueryable<Income> IncomesOf(long id) => db.Incomes.Where(i => i.AccountId == id);
    private IQueryable<Transfer> TransfersOf(long id) => db.Transfers.Where(t => t.FromAccountId == id || t.ToAccountId == id);
    private IQueryable<Card> CardsOf(long id) => db.Cards.Where(c => c.AccountId == id);
}
