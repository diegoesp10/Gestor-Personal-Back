using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261214110725_RepostajesWaylet : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "refuels",
            schema: "dbo",
            columns: table => new
            {
                expense_id = table.Column<long>(type: "bigint", nullable: false),
                time = table.Column<TimeOnly>(type: "time(0)", precision: 0, nullable: false),
                station = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                saved_cents = table.Column<long>(type: "bigint", nullable: false),
                earned_cents = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_refuels", x => x.expense_id);
                table.CheckConstraint("CK_refuels_cents", "[saved_cents] >= 0 AND [earned_cents] >= 0");
                table.ForeignKey(
                    name: "FK_refuels_expenses_expense_id",
                    column: x => x.expense_id,
                    principalSchema: "dbo",
                    principalTable: "expenses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.Sql("""
            IF USER_ID(N'gestor_app') IS NOT NULL
                GRANT SELECT ON dbo.refuels TO gestor_app;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "refuels",
            schema: "dbo");
    }
}
