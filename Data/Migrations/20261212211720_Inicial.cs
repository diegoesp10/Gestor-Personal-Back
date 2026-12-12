using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261212211720_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "dbo");

        migrationBuilder.CreateTable(
            name: "accounts",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                provider = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                external_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_accounts", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "metadata",
            schema: "dbo",
            columns: table => new
            {
                seed_key = table.Column<string>(type: "varchar(50)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_metadata", x => x.seed_key);
            });

        migrationBuilder.CreateTable(
            name: "expenses",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                date = table.Column<DateOnly>(type: "date", nullable: false),
                title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                category = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                cents = table.Column<long>(type: "bigint", nullable: false),
                included = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                origin = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                account_id = table.Column<long>(type: "bigint", nullable: true),
                external_id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_expenses", x => x.id);
                table.CheckConstraint("CK_expenses_cents", "[cents] > 0");
                table.ForeignKey(
                    name: "FK_expenses_accounts_account_id",
                    column: x => x.account_id,
                    principalSchema: "dbo",
                    principalTable: "accounts",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_accounts_provider_external_id",
            schema: "dbo",
            table: "accounts",
            columns: new[] { "provider", "external_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "bank_entry",
            schema: "dbo",
            table: "expenses",
            columns: new[] { "account_id", "external_id" },
            unique: true,
            filter: "[account_id] IS NOT NULL AND [external_id] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "by_date",
            schema: "dbo",
            table: "expenses",
            column: "date");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "expenses",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "metadata",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "accounts",
            schema: "dbo");
    }
}
