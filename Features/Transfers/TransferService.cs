using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Transfers;

public sealed class TransferService(GestorDbContext db, CurrentUser user)
{
    // Única puerta a la tabla: nadie puede editar ni borrar transferencias de otro usuario.
    private IQueryable<Transfer> Mine
    {
        get
        {
            var userId = user.Id;
            return db.Transfers.Where(t => t.UserId == userId);
        }
    }

    /// <summary>Indica si las cuentas son del usuario y llevan saldo. Los monederos no lo llevan.</summary>
    public async Task<bool> CanUseAsync(long[] accounts, CancellationToken token)
    {
        var userId = user.Id;
        return await db.Accounts.CountAsync(a => a.UserId == userId && a.Kind != AccountKind.Wallet && accounts.Contains(a.Id), token) == accounts.Length;
    }

    public async Task<long> CreateAsync(TransferRequest request, CancellationToken token)
    {
        var transfer = new Transfer
        {
            UserId = user.Id, Date = request.Date, Cents = request.Cents, Description = request.CleanDescription,
            FromAccountId = request.FromAccountId, ToAccountId = request.ToAccountId
        };
        db.Add(transfer);
        await db.SaveChangesAsync(token);
        return transfer.Id;
    }

    public async Task<bool> UpdateAsync(long id, TransferRequest request, CancellationToken token)
    {
        var description = request.CleanDescription;
        return await Mine.Where(t => t.Id == id).ExecuteUpdateAsync(set => set
            .SetProperty(t => t.Date, request.Date)
            .SetProperty(t => t.Cents, request.Cents)
            .SetProperty(t => t.Description, description)
            .SetProperty(t => t.FromAccountId, request.FromAccountId)
            .SetProperty(t => t.ToAccountId, request.ToAccountId), token) == 1;
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken token) =>
        await Mine.Where(t => t.Id == id).ExecuteDeleteAsync(token) == 1;
}
