using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261214091448_TicketsDeGastos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "expense_receipts",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                expense_id = table.Column<long>(type: "bigint", nullable: false),
                name = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                content_type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                content = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                size_bytes = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_expense_receipts", x => x.id);
                table.CheckConstraint("CK_expense_receipt_source", "([url] IS NOT NULL AND [content] IS NULL AND [content_type] IS NULL AND [size_bytes] = 0) OR ([url] IS NULL AND [content] IS NOT NULL AND [content_type] IS NOT NULL AND [size_bytes] BETWEEN 1 AND 8388608)");
                table.ForeignKey(
                    name: "FK_expense_receipts_expenses_expense_id",
                    column: x => x.expense_id,
                    principalSchema: "dbo",
                    principalTable: "expenses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_expense_receipts_expense_id",
            schema: "dbo",
            table: "expense_receipts",
            column: "expense_id");

        migrationBuilder.Sql("""
            IF USER_ID(N'gestor_app') IS NOT NULL
                GRANT SELECT, INSERT, DELETE ON dbo.expense_receipts TO gestor_app;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "expense_receipts",
            schema: "dbo");
    }
}
