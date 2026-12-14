using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

/// <summary>
/// Usuario limitado con el que el contenedor entra en SQL Server. Lo crea «dotnet ef database update» tras las
/// migraciones si hay contraseña en <see cref="PasswordKey"/>. Sus permisos son los del rol gestor_api, que está en las migraciones.
/// </summary>
public static partial class DatabaseLogin
{
    public const string PasswordKey = "Database:AppPassword";

    // CREATE LOGIN no admite parámetros: QUOTENAME escapa la contraseña dentro del propio SQL Server.
    private const string Script = """
        DECLARE @sql nvarchar(max);
        IF SUSER_ID(N'gestor_app') IS NULL
        BEGIN
            SET @sql = N'CREATE LOGIN gestor_app WITH PASSWORD = N' + QUOTENAME({0}, '''') + N', DEFAULT_DATABASE = ' + QUOTENAME(DB_NAME());
            EXEC sys.sp_executesql @sql;
        END;
        IF USER_ID(N'gestor_app') IS NULL
            CREATE USER gestor_app FOR LOGIN gestor_app;
        IF DATABASE_PRINCIPAL_ID(N'gestor_api') IS NOT NULL
            ALTER ROLE gestor_api ADD MEMBER gestor_app;
        """;

    /// <summary>Se puede repetir: no cambia la contraseña de un usuario que ya existe.</summary>
    public static void Ensure(DbContext context, string? password)
    {
        if (string.IsNullOrEmpty(password)) return;
        if (!ValidPassword().IsMatch(password))
            throw new InvalidOperationException($"{PasswordKey} debe tener entre 24 y 100 letras, cifras, ! o _.");

        context.Database.ExecuteSqlRaw(Script, password);
    }

    [GeneratedRegex(@"\A[A-Za-z0-9!_]{24,100}\z")]
    private static partial Regex ValidPassword();
}
