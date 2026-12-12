using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.PaymentMethods;

public enum PaymentMethodChange { Done, NotFound, DuplicateName }

public sealed class PaymentMethodService(GestorDbContext db, CurrentUser user)
{
    // Única puerta a la tabla: nadie puede leer, usar ni cambiar tarjetas o cuentas de otro usuario.
    private IQueryable<PaymentMethod> Mine
    {
        get
        {
            var userId = user.Id;
            return db.PaymentMethods.Where(p => p.UserId == userId);
        }
    }

    public Task<List<PaymentMethodResponse>> ListAsync(CancellationToken token) => Mine
        .OrderBy(p => p.Kind == PaymentMethodKind.Card ? 0 : 1).ThenBy(p => p.Name)
        .Select(p => new PaymentMethodResponse(p.Id, p.Kind, p.Name, p.LastDigits))
        .ToListAsync(token);

    public Task<bool> ExistsAsync(long id, CancellationToken token) => Mine.AnyAsync(p => p.Id == id, token);

    /// <summary>Crea una tarjeta o cuenta. Devuelve null si el nombre ya existe.</summary>
    public async Task<PaymentMethodResponse?> CreateAsync(PaymentMethodRequest request, CancellationToken token)
    {
        var method = new PaymentMethod
        {
            UserId = user.Id, Kind = request.Kind, Name = request.Name!.Trim(), LastDigits = request.LastDigits!
        };
        db.Add(method);
        return await TrySaveAsync(token)
            ? new PaymentMethodResponse(method.Id, method.Kind, method.Name, method.LastDigits)
            : null;
    }

    public async Task<PaymentMethodChange> UpdateAsync(long id, PaymentMethodRequest request, CancellationToken token)
    {
        if (await Mine.SingleOrDefaultAsync(p => p.Id == id, token) is not { } method) return PaymentMethodChange.NotFound;
        method.Kind = request.Kind;
        method.Name = request.Name!.Trim();
        method.LastDigits = request.LastDigits!;
        return await TrySaveAsync(token) ? PaymentMethodChange.Done : PaymentMethodChange.DuplicateName;
    }

    // Sus gastos no se borran: la clave ajena los deja sin asignar.
    public async Task<bool> DeleteAsync(long id, CancellationToken token)
        => await Mine.Where(p => p.Id == id).ExecuteDeleteAsync(token) == 1;

    public async Task<bool> AssignPendingAsync(long id, CancellationToken token)
    {
        if (!await ExistsAsync(id, token)) return false;
        var userId = user.Id;
        await db.Expenses
            .Where(e => e.UserId == userId && e.Category == ExpenseCategories.Card && e.PaymentMethodId == null)
            .ExecuteUpdateAsync(set => set.SetProperty(e => e.PaymentMethodId, id), token);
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
