using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

public static class DbUpdateExceptionExtensions
{
    // Errores de SQL Server al repetir un valor único.
    private const int DuplicateKey = 2601;
    private const int UniqueConstraint = 2627;

    /// <summary>Guarda los cambios. Devuelve false si repiten un valor único, como un nombre.</summary>
    public static async Task<bool> TrySaveAsync(this DbContext db, CancellationToken token)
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

    public static bool IsDuplicate(this DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: DuplicateKey or UniqueConstraint };
}
