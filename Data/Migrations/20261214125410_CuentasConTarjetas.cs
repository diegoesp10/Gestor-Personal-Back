using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261214125410_CuentasConTarjetas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "bank_entry",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropIndex(
            name: "IX_accounts_user_id_provider_external_id",
            schema: "dbo",
            table: "accounts");

        migrationBuilder.AlterColumn<string>(
            name: "provider",
            schema: "dbo",
            table: "accounts",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(80)",
            oldMaxLength: 80);

        migrationBuilder.AlterColumn<string>(
            name: "name",
            schema: "dbo",
            table: "accounts",
            type: "nvarchar(40)",
            maxLength: 40,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120);

        migrationBuilder.AlterColumn<string>(
            name: "external_id",
            schema: "dbo",
            table: "accounts",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200);

        migrationBuilder.AddColumn<string>(
            name: "kind",
            schema: "dbo",
            table: "accounts",
            type: "varchar(10)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "last_digits",
            schema: "dbo",
            table: "accounts",
            type: "char(4)",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "opening_cents",
            schema: "dbo",
            table: "accounts",
            type: "bigint",
            nullable: true);

        // Las cuentas que había solo venían de importaciones. Si coinciden con una forma de pago, son la misma.
        migrationBuilder.Sql("""
            UPDATE a SET kind = 'Wallet', last_digits = p.last_digits
            FROM dbo.accounts a LEFT JOIN dbo.payment_methods p ON p.user_id = a.user_id AND p.name = a.name AND p.kind = 'Account';
            INSERT dbo.accounts (user_id, kind, name, last_digits)
            SELECT p.user_id, 'Bank', p.name, p.last_digits FROM dbo.payment_methods p
            WHERE p.kind = 'Account' AND NOT EXISTS (SELECT 1 FROM dbo.accounts a WHERE a.user_id = p.user_id AND a.name = p.name)
            ORDER BY p.id;
            """);

        // Las tarjetas y los ingresos necesitan una cuenta: quien no tenga ningún banco recibe uno genérico, que luego puede renombrar.
        migrationBuilder.Sql("""
            INSERT dbo.accounts (user_id, kind, name)
            SELECT u.id, 'Bank', N'Cuenta 1' FROM dbo.users u
            WHERE NOT EXISTS (SELECT 1 FROM dbo.accounts a WHERE a.user_id = u.id AND a.kind = 'Bank')
                AND (EXISTS (SELECT 1 FROM dbo.payment_methods p WHERE p.user_id = u.id AND p.kind = 'Card')
                    OR EXISTS (SELECT 1 FROM dbo.incomes i WHERE i.user_id = u.id));
            """);

        migrationBuilder.AlterColumn<string>(
            name: "kind",
            schema: "dbo",
            table: "accounts",
            type: "varchar(10)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(10)",
            oldNullable: true);

        migrationBuilder.CreateTable(
            name: "cards",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                account_id = table.Column<long>(type: "bigint", nullable: false),
                name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                last_digits = table.Column<string>(type: "char(4)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_cards", x => x.id);
                table.CheckConstraint("CK_cards_last_digits", "[last_digits] LIKE '[0-9][0-9][0-9][0-9]'");
                table.ForeignKey(
                    name: "FK_cards_accounts_account_id",
                    column: x => x.account_id,
                    principalSchema: "dbo",
                    principalTable: "accounts",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "FK_cards_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "dbo",
                    principalTable: "users",
                    principalColumn: "id");
            });

        // Cada tarjeta conserva su id y queda asociada al primer banco de su usuario.
        migrationBuilder.Sql("""
            SET IDENTITY_INSERT dbo.cards ON;
            INSERT dbo.cards (id, user_id, account_id, name, last_digits)
            SELECT p.id, p.user_id, (SELECT MIN(a.id) FROM dbo.accounts a WHERE a.user_id = p.user_id AND a.kind = 'Bank'), p.name, p.last_digits
            FROM dbo.payment_methods p WHERE p.kind = 'Card';
            SET IDENTITY_INSERT dbo.cards OFF;
            """);

        migrationBuilder.AddColumn<long>(
            name: "card_id",
            schema: "dbo",
            table: "expenses",
            type: "bigint",
            nullable: true);

        // Los gastos pasan a la cuenta de su tarjeta o a la cuenta con la que se pagaron.
        migrationBuilder.Sql("""
            UPDATE e SET card_id = c.id, account_id = c.account_id
            FROM dbo.expenses e JOIN dbo.cards c ON c.id = e.payment_method_id;
            UPDATE e SET account_id = a.id
            FROM dbo.expenses e JOIN dbo.payment_methods p ON p.id = e.payment_method_id AND p.kind = 'Account'
            JOIN dbo.accounts a ON a.user_id = p.user_id AND a.name = p.name;
            """);

        migrationBuilder.AlterColumn<long>(
            name: "account_id",
            schema: "dbo",
            table: "expenses",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true);

        migrationBuilder.AddColumn<long>(
            name: "account_id",
            schema: "dbo",
            table: "incomes",
            type: "bigint",
            nullable: true);

        // Los ingresos entran en el primer banco de su usuario.
        migrationBuilder.Sql("""
            UPDATE i SET account_id = (SELECT MIN(a.id) FROM dbo.accounts a WHERE a.user_id = i.user_id AND a.kind = 'Bank')
            FROM dbo.incomes i;
            """);

        migrationBuilder.AlterColumn<long>(
            name: "account_id",
            schema: "dbo",
            table: "incomes",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true);

        migrationBuilder.DropForeignKey(
            name: "FK_expenses_payment_methods_payment_method_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropIndex(
            name: "IX_expenses_payment_method_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropColumn(
            name: "payment_method_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.DropTable(
            name: "payment_methods",
            schema: "dbo");

        migrationBuilder.CreateIndex(
            name: "IX_incomes_account_id",
            schema: "dbo",
            table: "incomes",
            column: "account_id");

        migrationBuilder.CreateIndex(
            name: "bank_entry",
            schema: "dbo",
            table: "expenses",
            columns: new[] { "account_id", "external_id" },
            unique: true,
            filter: "[external_id] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_expenses_card_id",
            schema: "dbo",
            table: "expenses",
            column: "card_id");

        migrationBuilder.CreateIndex(
            name: "IX_accounts_user_id_name",
            schema: "dbo",
            table: "accounts",
            columns: new[] { "user_id", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_accounts_user_id_provider_external_id",
            schema: "dbo",
            table: "accounts",
            columns: new[] { "user_id", "provider", "external_id" },
            unique: true,
            filter: "[provider] IS NOT NULL AND [external_id] IS NOT NULL");

        migrationBuilder.AddCheckConstraint(
            name: "CK_accounts_last_digits",
            schema: "dbo",
            table: "accounts",
            sql: "[last_digits] LIKE '[0-9][0-9][0-9][0-9]'");

        migrationBuilder.CreateIndex(
            name: "IX_cards_account_id",
            schema: "dbo",
            table: "cards",
            column: "account_id");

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

        migrationBuilder.AddForeignKey(
            name: "FK_incomes_accounts_account_id",
            schema: "dbo",
            table: "incomes",
            column: "account_id",
            principalSchema: "dbo",
            principalTable: "accounts",
            principalColumn: "id");
    }

    /// <summary>No se puede deshacer: las cuentas en efectivo, los saldos y la cuenta de cada ingreso no existían antes. Hay que restaurar una copia.</summary>
    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("Esta migración no se puede deshacer. Restaura una copia de seguridad.");
}
