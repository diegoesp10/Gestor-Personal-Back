using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261212220452_DatosPorUsuario : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "by_date",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropIndex(
            name: "IX_accounts_provider_external_id",
            schema: "dbo",
            table: "accounts");

        AddOwner(migrationBuilder, "expenses");

        AddOwner(migrationBuilder, "accounts");

        migrationBuilder.CreateIndex(
            name: "by_user_date",
            schema: "dbo",
            table: "expenses",
            columns: new[] { "user_id", "date" });

        migrationBuilder.CreateIndex(
            name: "IX_accounts_user_id_provider_external_id",
            schema: "dbo",
            table: "accounts",
            columns: new[] { "user_id", "provider", "external_id" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_accounts_users_user_id",
            schema: "dbo",
            table: "accounts",
            column: "user_id",
            principalSchema: "dbo",
            principalTable: "users",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "FK_expenses_users_user_id",
            schema: "dbo",
            table: "expenses",
            column: "user_id",
            principalSchema: "dbo",
            principalTable: "users",
            principalColumn: "id");
    }

    // Lo que ya existía pasa al primer usuario creado. Si hay datos y ningún usuario, la migración falla y no cambia nada.
    private static void AddOwner(MigrationBuilder migrationBuilder, string table)
    {
        migrationBuilder.AddColumn<long>(name: "user_id", schema: "dbo", table: table, type: "bigint", nullable: true);
        migrationBuilder.Sql($"EXEC(N'UPDATE dbo.{table} SET user_id = (SELECT MIN(id) FROM dbo.users)')");
        migrationBuilder.AlterColumn<long>(name: "user_id", schema: "dbo", table: table, type: "bigint", nullable: false,
            oldClrType: typeof(long), oldType: "bigint", oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_accounts_users_user_id",
            schema: "dbo",
            table: "accounts");

        migrationBuilder.DropForeignKey(
            name: "FK_expenses_users_user_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropIndex(
            name: "by_user_date",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropIndex(
            name: "IX_accounts_user_id_provider_external_id",
            schema: "dbo",
            table: "accounts");

        migrationBuilder.DropColumn(
            name: "user_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropColumn(
            name: "user_id",
            schema: "dbo",
            table: "accounts");

        migrationBuilder.CreateIndex(
            name: "by_date",
            schema: "dbo",
            table: "expenses",
            column: "date");

        migrationBuilder.CreateIndex(
            name: "IX_accounts_provider_external_id",
            schema: "dbo",
            table: "accounts",
            columns: new[] { "provider", "external_id" },
            unique: true);
    }
}
