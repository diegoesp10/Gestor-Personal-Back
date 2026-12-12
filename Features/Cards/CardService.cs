using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Cards;

public enum CardChange { Done, NotFound, DuplicateName }

public sealed class CardService(GestorDbContext db, CurrentUser user)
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

    public Task<List<CardResponse>> ListAsync(CancellationToken token) => Mine
        .OrderBy(c => c.Name)
        .Select(c => new CardResponse(c.Id, c.Name, c.LastDigits))
        .ToListAsync(token);

    public Task<bool> ExistsAsync(long id, CancellationToken token) => Mine.AnyAsync(c => c.Id == id, token);

    /// <summary>Crea una tarjeta. Devuelve null si el nombre ya existe.</summary>
    public async Task<CardResponse?> CreateAsync(CardRequest request, CancellationToken token)
    {
        var card = new Card { UserId = user.Id, Name = request.Name!.Trim(), LastDigits = request.LastDigits! };
        db.Add(card);
        return await TrySaveAsync(token) ? new CardResponse(card.Id, card.Name, card.LastDigits) : null;
    }

    public async Task<CardChange> UpdateAsync(long id, CardRequest request, CancellationToken token)
    {
        if (await Mine.SingleOrDefaultAsync(c => c.Id == id, token) is not { } card) return CardChange.NotFound;
        card.Name = request.Name!.Trim();
        card.LastDigits = request.LastDigits!;
        return await TrySaveAsync(token) ? CardChange.Done : CardChange.DuplicateName;
    }

    // Sus gastos no se borran: la clave ajena los deja sin tarjeta asignada.
    public async Task<bool> DeleteAsync(long id, CancellationToken token)
        => await Mine.Where(c => c.Id == id).ExecuteDeleteAsync(token) == 1;

    public async Task<bool> AssignPendingAsync(long id, CancellationToken token)
    {
        if (!await ExistsAsync(id, token)) return false;
        var userId = user.Id;
        await db.Expenses
            .Where(e => e.UserId == userId && e.Category == ExpenseCategories.Card && e.CardId == null)
            .ExecuteUpdateAsync(set => set.SetProperty(e => e.CardId, id), token);
        return true;
    }

    private async Task<bool> TrySaveAsync(CancellationToken token)
    {
        try
        {
            await db.SaveChangesAsync(token);
            return true;
        }
        catch (DbUpdateException e) when (e.IsDuplicate())
        {
            return false;
        }
    }
}
