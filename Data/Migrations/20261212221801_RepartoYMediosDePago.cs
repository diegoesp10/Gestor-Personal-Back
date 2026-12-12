using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261212221801_RepartoYMediosDePago : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_expenses_cards_card_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.RenameColumn(
            name: "card_id",
            schema: "dbo",
            table: "expenses",
            newName: "payment_method_id");

        migrationBuilder.RenameIndex(
            name: "IX_expenses_card_id",
            schema: "dbo",
            table: "expenses",
            newName: "IX_expenses_payment_method_id");

        migrationBuilder.AddColumn<bool>(
            name: "shared",
            schema: "dbo",
            table: "expenses",
            type: "bit",
            nullable: false,
            defaultValue: false);

        // Hasta ahora, lo compartido era el hogar. El resto queda como 100 % del usuario.
        migrationBuilder.Sql(
            "EXEC(N'UPDATE dbo.expenses SET shared = 1 WHERE category IN (N''Alquiler'', N''Energía'', N''Agua'', N''Internet'')')");

        migrationBuilder.CreateTable(
            name: "payment_methods",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                kind = table.Column<string>(type: "varchar(10)", nullable: false),
                name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                last_digits = table.Column<string>(type: "char(4)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_payment_methods", x => x.id);
                table.CheckConstraint("CK_payment_methods_last_digits", "[last_digits] LIKE '[0-9][0-9][0-9][0-9]'");
                table.ForeignKey(
                    name: "FK_payment_methods_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "dbo",
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_payment_methods_user_id_name",
            schema: "dbo",
            table: "payment_methods",
            columns: new[] { "user_id", "name" },
            unique: true);

        // Las tarjetas existentes conservan su id, así que los gastos siguen vinculados.
        migrationBuilder.Sql("""
            EXEC(N'SET IDENTITY_INSERT dbo.payment_methods ON;
            INSERT dbo.payment_methods (id, user_id, kind, name, last_digits)
            SELECT id, user_id, ''Card'', name, last_digits FROM dbo.cards;
            SET IDENTITY_INSERT dbo.payment_methods OFF;')
            """);

        migrationBuilder.DropTable(
            name: "cards",
            schema: "dbo");

        migrationBuilder.AddForeignKey(
            name: "FK_expenses_payment_methods_payment_method_id",
            schema: "dbo",
            table: "expenses",
            column: "payment_method_id",
            principalSchema: "dbo",
            principalTable: "payment_methods",
            principalColumn: "id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_expenses_payment_methods_payment_method_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropTable(
            name: "payment_methods",
            schema: "dbo");

        migrationBuilder.DropColumn(
            name: "shared",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.RenameColumn(
            name: "payment_method_id",
            schema: "dbo",
            table: "expenses",
            newName: "card_id");

        migrationBuilder.RenameIndex(
            name: "IX_expenses_payment_method_id",
            schema: "dbo",
            table: "expenses",
            newName: "IX_expenses_card_id");

        migrationBuilder.CreateTable(
            name: "cards",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                last_digits = table.Column<string>(type: "char(4)", nullable: false),
                name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                user_id = table.Column<long>(type: "bigint", nullable: false)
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
}
