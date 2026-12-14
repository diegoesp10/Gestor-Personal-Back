using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Menus;

public enum MenuChange { Done, NotFound, DuplicateName }

public sealed class MenuService(GestorDbContext db, CurrentUser user)
{
    // Única puerta a la tabla: nadie puede leer ni cambiar menús de otro usuario.
    private IQueryable<Menu> Mine
    {
        get
        {
            var userId = user.Id;
            return db.Menus.Where(m => m.UserId == userId);
        }
    }

    public Task<List<MenuResponse>> ListAsync(CancellationToken token) => Mine
        .OrderBy(m => m.Id)
        .Select(m => new MenuResponse(m.Id, m.Area, m.Name, m.Icon))
        .ToListAsync(token);

    /// <summary>Crea un menú. Devuelve null si ya hay uno con ese nombre en la misma área.</summary>
    public async Task<MenuResponse?> CreateAsync(MenuRequest request, CancellationToken token)
    {
        var menu = new Menu { UserId = user.Id, Area = request.Area, Name = request.CleanName, Icon = request.Icon! };
        db.Add(menu);
        try
        {
            await db.SaveChangesAsync(token);
            return new MenuResponse(menu.Id, menu.Area, menu.Name, menu.Icon);
        }
        catch (DbUpdateException e) when (e.IsDuplicate())
        {
            return null;
        }
    }

    /// <summary>Cambia el nombre y el icono. Sus movimientos pasan a la categoría con el nombre nuevo.</summary>
    public async Task<MenuChange> UpdateAsync(long id, MenuRequest request, CancellationToken token)
    {
        // EnableRetryOnFailure exige que la transacción entera se pueda repetir.
        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(token);
            if (await Mine.SingleOrDefaultAsync(m => m.Id == id, token) is not { } menu) return MenuChange.NotFound;

            var previous = menu.Category;
            menu.Name = request.CleanName;
            menu.Icon = request.Icon!;
            try
            {
                await db.SaveChangesAsync(token);
            }
            catch (DbUpdateException e) when (e.IsDuplicate())
            {
                return MenuChange.DuplicateName;
            }

            if (previous != menu.Category) await MoveAsync(menu.Area, previous, menu.Category, token);
            await transaction.CommitAsync(token);
            return MenuChange.Done;
        });
    }

    /// <summary>Elimina el menú. Sus movimientos se conservan con su categoría.</summary>
    public async Task<bool> DeleteAsync(long id, CancellationToken token) =>
        await Mine.Where(m => m.Id == id).ExecuteDeleteAsync(token) == 1;

    private Task<int> MoveAsync(MenuArea area, string from, string to, CancellationToken token)
    {
        var userId = user.Id;
        return area == MenuArea.Expense
            ? db.Expenses.Where(e => e.UserId == userId && e.Category == from)
                .ExecuteUpdateAsync(set => set.SetProperty(e => e.Category, to), token)
            : db.Incomes.Where(i => i.UserId == userId && i.Kind == from)
                .ExecuteUpdateAsync(set => set.SetProperty(i => i.Kind, to), token);
    }
}
