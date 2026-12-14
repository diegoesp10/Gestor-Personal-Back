using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <summary>
/// Reúne en el rol gestor_api lo que la API puede hacer en cada tabla: datos sí, estructura no.
/// Cada tabla nueva debe conceder sus permisos al rol en su propia migración.
/// </summary>
public partial class _20261214160936_PermisosDeLaApi : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF DATABASE_PRINCIPAL_ID(N'gestor_api') IS NULL
                EXEC(N'CREATE ROLE gestor_api');
            """);

        migrationBuilder.Sql("""
            GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.expenses TO gestor_api;
            GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.incomes TO gestor_api;
            GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.transfers TO gestor_api;
            GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.menus TO gestor_api;
            GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.accounts TO gestor_api;
            GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.cards TO gestor_api;
            GRANT SELECT, INSERT, DELETE ON dbo.expense_receipts TO gestor_api;
            GRANT SELECT, INSERT, UPDATE ON dbo.users TO gestor_api;
            GRANT SELECT ON dbo.refuels TO gestor_api;
            """);

        // Las bases anteriores ya tienen el usuario: conserva su acceso a través del rol.
        migrationBuilder.Sql("""
            IF USER_ID(N'gestor_app') IS NOT NULL
                ALTER ROLE gestor_api ADD MEMBER gestor_app;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF USER_ID(N'gestor_app') IS NOT NULL
                ALTER ROLE gestor_api DROP MEMBER gestor_app;
            DROP ROLE gestor_api;
            """);
    }
}
