using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261212225154_GastosConTarjetaOCuenta : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_expenses_payment_methods_payment_method_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.AlterColumn<string>(
            name: "last_digits",
            schema: "dbo",
            table: "payment_methods",
            type: "char(4)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "char(4)");

        // Los gastos sin asignar pasan a una tarjeta o cuenta genérica de su usuario, que luego puede renombrar.
        AssignPending(migrationBuilder, "Account", "Cuenta 1", "shared = 1");
        AssignPending(migrationBuilder, "Card", "Tarjeta 1", "1 = 1");

        migrationBuilder.AlterColumn<long>(
            name: "payment_method_id",
            schema: "dbo",
            table: "expenses",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_expenses_payment_methods_payment_method_id",
            schema: "dbo",
            table: "expenses",
            column: "payment_method_id",
            principalSchema: "dbo",
            principalTable: "payment_methods",
            principalColumn: "id");
    }

    private static void AssignPending(MigrationBuilder migrationBuilder, string kind, string name, string condition) =>
        migrationBuilder.Sql($"""
            INSERT dbo.payment_methods (user_id, kind, name)
            SELECT DISTINCT e.user_id, '{kind}', N'{name}' FROM dbo.expenses e
            WHERE e.payment_method_id IS NULL AND {condition}
                AND NOT EXISTS (SELECT 1 FROM dbo.payment_methods p WHERE p.user_id = e.user_id AND p.name = N'{name}');
            UPDATE e SET payment_method_id = p.id
            FROM dbo.expenses e JOIN dbo.payment_methods p ON p.user_id = e.user_id AND p.name = N'{name}'
            WHERE e.payment_method_id IS NULL AND {condition};
            """);

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_expenses_payment_methods_payment_method_id",
            schema: "dbo",
            table: "expenses");

        migrationBuilder.AlterColumn<string>(
            name: "last_digits",
            schema: "dbo",
            table: "payment_methods",
            type: "char(4)",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "char(4)",
            oldNullable: true);

        migrationBuilder.AlterColumn<long>(
            name: "payment_method_id",
            schema: "dbo",
            table: "expenses",
            type: "bigint",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "bigint");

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
}
