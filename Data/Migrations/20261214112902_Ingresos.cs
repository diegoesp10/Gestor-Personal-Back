using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261214112902_Ingresos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "incomes",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                date = table.Column<DateOnly>(type: "date", nullable: false),
                kind = table.Column<string>(type: "varchar(20)", nullable: false),
                title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                cents = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_incomes", x => x.id);
                table.CheckConstraint("CK_incomes_cents", "[cents] > 0");
                table.ForeignKey(
                    name: "FK_incomes_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "dbo",
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "incomes_by_user_date",
            schema: "dbo",
            table: "incomes",
            columns: new[] { "user_id", "date" });

        migrationBuilder.Sql("""
            IF USER_ID(N'gestor_app') IS NOT NULL
                GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.incomes TO gestor_app;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "incomes",
            schema: "dbo");
    }
}
