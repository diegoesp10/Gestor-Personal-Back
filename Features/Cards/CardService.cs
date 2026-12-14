using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Accounts;
using GestorPersonal.Features.Auth;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Cards;

public enum CardChange { Done, NotFound, UnknownAccount, DuplicateName }

public sealed class CardService(GestorDbContext db, CurrentUser user, AccountFlows flows)
{
    // Única puerta a la tabla: nadie puede leer, usar ni cambiar tarjetas de otro usuario.
    private IQueryable<Card> Mine
    {
        get
        {
            var userId = user.Id;
            return db.Cards.Where(c => c.UserId == userId);
        }
    }

    /// <summary>Cuenta a la que está asociada una tarjeta, o null si no existe.</summary>
    public Task<long?> AccountOfAsync(long id, CancellationToken token) =>
        Mine.Where(c => c.Id == id).Select(c => (long?)c.AccountId).SingleOrDefaultAsync(token);

    public async Task<(CardChange Change, CardResponse? Card)> CreateAsync(CardRequest request, CancellationToken token)
    {
        if (!await HasAccountAsync(request.AccountId, token)) return (CardChange.UnknownAccount, null);
        var card = new Card
        {
            UserId = user.Id, AccountId = request.AccountId, Name = request.Name!.Trim(), LastDigits = request.LastDigits
        };
        db.Add(card);
        return await db.TrySaveAsync(token) ? (CardChange.Done, CardResponse.From(card)) : (CardChange.DuplicateName, null);
    }

    /// <summary>Cambia una tarjeta. Si pasa a otra cuenta, sus gastos van con ella, sin alterar los saldos.</summary>
    public async Task<CardChange> UpdateAsync(long id, CardRequest request, CancellationToken token)
    {
        if (!await HasAccountAsync(request.AccountId, token)) return CardChange.UnknownAccount;

        // EnableRetryOnFailure exige que la transacción entera se pueda repetir.
        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(token);
            if (await Mine.SingleOrDefaultAsync(c => c.Id == id, token) is not { } card) return CardChange.NotFound;
            var moved = card.AccountId != request.AccountId;
            card.AccountId = request.AccountId;
            card.Name = request.Name!.Trim();
            card.LastDigits = request.LastDigits;
            if (!await db.TrySaveAsync(token)) return CardChange.DuplicateName;

            if (moved)
                await flows.KeepBalancesAsync(() => db.Expenses.Where(e => e.CardId == id)
                    .ExecuteUpdateAsync(set => set.SetProperty(e => e.AccountId, request.AccountId), token), token);
            await transaction.CommitAsync(token);
            return CardChange.Done;
        });
    }

    /// <summary>Elimina una tarjeta. Sus gastos se conservan en la cuenta, ya sin tarjeta.</summary>
    public async Task<bool> DeleteAsync(long id, CancellationToken token) =>
        await Mine.Where(c => c.Id == id).ExecuteDeleteAsync(token) == 1;

    private Task<bool> HasAccountAsync(long accountId, CancellationToken token)
    {
        var userId = user.Id;
        return db.Accounts.AnyAsync(a => a.Id == accountId && a.UserId == userId, token);
    }
}
