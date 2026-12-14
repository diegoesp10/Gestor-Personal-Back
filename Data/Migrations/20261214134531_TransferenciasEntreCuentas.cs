using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261214134531_TransferenciasEntreCuentas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "transfers",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                date = table.Column<DateOnly>(type: "date", nullable: false),
                cents = table.Column<long>(type: "bigint", nullable: false),
                description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                from_account_id = table.Column<long>(type: "bigint", nullable: true),
                to_account_id = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_transfers", x => x.id);
                table.CheckConstraint("CK_transfers_accounts", "([from_account_id] IS NOT NULL OR [to_account_id] IS NOT NULL) AND ([from_account_id] IS NULL OR [to_account_id] IS NULL OR [from_account_id] <> [to_account_id])");
                table.CheckConstraint("CK_transfers_cents", "[cents] > 0");
                table.ForeignKey(
                    name: "FK_transfers_accounts_from_account_id",
                    column: x => x.from_account_id,
                    principalSchema: "dbo",
                    principalTable: "accounts",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "FK_transfers_accounts_to_account_id",
                    column: x => x.to_account_id,
                    principalSchema: "dbo",
                    principalTable: "accounts",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "FK_transfers_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "dbo",
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_transfers_from_account_id",
            schema: "dbo",
            table: "transfers",
            column: "from_account_id");

        migrationBuilder.CreateIndex(
            name: "IX_transfers_to_account_id",
            schema: "dbo",
            table: "transfers",
            column: "to_account_id");

        migrationBuilder.CreateIndex(
            name: "transfers_by_user_date",
            schema: "dbo",
            table: "transfers",
            columns: new[] { "user_id", "date" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "transfers",
            schema: "dbo");
    }
}
