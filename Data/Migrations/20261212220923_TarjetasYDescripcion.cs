using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261212220923_TarjetasYDescripcion : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "card_id",
            schema: "dbo",
            table: "expenses",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "description",
            schema: "dbo",
            table: "expenses",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "cards",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                last_digits = table.Column<string>(type: "char(4)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_cards", x => x.id);
                table.CheckConstraint("CK_cards_last_digits", "[last_digits] LIKE '[0-9][0-9][0-9][0-9]'");
                table.ForeignKey(
                    name: "FK_cards_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "dbo",
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_expenses_card_id",
            schema: "dbo",
            table: "expenses",
            column: "card_id");

        migrationBuilder.CreateIndex(
            name: "IX_cards_user_id_name",
            schema: "dbo",
            table: "cards",
            columns: new[] { "user_id", "name" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_expenses_cards_card_id",
            schema: "dbo",
            table: "expenses",
            column: "card_id",
            principalSchema: "dbo",
            principalTable: "cards",
            principalColumn: "id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_expenses_cards_card_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropTable(
            name: "cards",
            schema: "dbo");

        migrationBuilder.DropIndex(
            name: "IX_expenses_card_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropColumn(
            name: "card_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropColumn(
            name: "description",
            schema: "dbo",
            table: "expenses");
    }
}
