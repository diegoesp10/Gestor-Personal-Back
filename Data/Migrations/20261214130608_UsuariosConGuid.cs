using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <summary>
/// El id de usuario pasa de número correlativo a GUID aleatorio.
/// SQL Server no convierte uno en otro: se añade la columna nueva, se copia la relación y se sustituye la antigua.
/// </summary>
public partial class _20261214130608_UsuariosConGuid : Migration
{
    private const string Schema = "dbo";
    private const string NewColumn = "new_user_id";

    private static readonly string[] Owned = ["accounts", "cards", "expenses", "incomes", "menus"];

    private static readonly UserIndex[] Indexes =
    [
        new("accounts", "IX_accounts_user_id_name", ["user_id", "name"], Unique: true),
        new("accounts", "IX_accounts_user_id_provider_external_id", ["user_id", "provider", "external_id"], Unique: true,
            Filter: "[provider] IS NOT NULL AND [external_id] IS NOT NULL"),
        new("cards", "IX_cards_user_id_name", ["user_id", "name"], Unique: true),
        new("expenses", "by_user_date", ["user_id", "date"], Unique: false),
        new("incomes", "incomes_by_user_date", ["user_id", "date"], Unique: false),
        new("menus", "IX_menus_user_id_area_name", ["user_id", "area", "name"], Unique: true),
    ];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(NewColumn, "users", "uniqueidentifier", schema: Schema, nullable: true);
        migrationBuilder.Sql($"UPDATE dbo.users SET {NewColumn} = NEWID();");

        foreach (var table in Owned)
        {
            migrationBuilder.AddColumn<Guid>(NewColumn, table, "uniqueidentifier", schema: Schema, nullable: true);
            migrationBuilder.Sql($"UPDATE t SET {NewColumn} = u.{NewColumn} FROM dbo.{table} t JOIN dbo.users u ON u.id = t.user_id;");
            migrationBuilder.DropForeignKey(ForeignKey(table), table, Schema);
        }

        foreach (var index in Indexes) migrationBuilder.DropIndex(index.Name, index.Table, Schema);
        migrationBuilder.DropPrimaryKey("PK_users", "users", Schema);

        Replace(migrationBuilder, "users", "id");
        migrationBuilder.AddPrimaryKey("PK_users", "users", "id", Schema);

        foreach (var table in Owned)
        {
            Replace(migrationBuilder, table, "user_id");
            migrationBuilder.AddForeignKey(ForeignKey(table), table, "user_id", "users", schema: Schema, principalSchema: Schema, principalColumn: "id");
        }

        foreach (var index in Indexes)
            migrationBuilder.CreateIndex(index.Name, index.Table, index.Columns, Schema, index.Unique, index.Filter);
    }

    /// <summary>No se puede deshacer: los números anteriores no se conservan. Hay que restaurar una copia.</summary>
    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("Esta migración no se puede deshacer. Restaura una copia de seguridad.");

    private static string ForeignKey(string table) => $"FK_{table}_users_user_id";

    private static void Replace(MigrationBuilder migrationBuilder, string table, string column)
    {
        migrationBuilder.DropColumn(column, table, Schema);
        migrationBuilder.RenameColumn(NewColumn, table, column, Schema);
        migrationBuilder.AlterColumn<Guid>(column, table, "uniqueidentifier", schema: Schema, nullable: false,
            oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
    }

    private sealed record UserIndex(string Table, string Name, string[] Columns, bool Unique, string Filter = null);
}
