using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

public static class DbUpdateExceptionExtensions
{
    // Errores de SQL Server al repetir un valor único.
    private const int DuplicateKey = 2601;
    private const int UniqueConstraint = 2627;

    public static bool IsDuplicate(this DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: DuplicateKey or UniqueConstraint };
}
