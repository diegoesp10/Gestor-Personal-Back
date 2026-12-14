using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261214120833_MenusPropios : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "kind",
            schema: "dbo",
            table: "incomes",
            type: "nvarchar(40)",
            maxLength: 40,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(20)");

        migrationBuilder.CreateTable(
            name: "menus",
            schema: "dbo",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                area = table.Column<string>(type: "varchar(10)", nullable: false),
                name = table.Column<string>(type: "nvarchar(33)", maxLength: 33, nullable: false),
                icon = table.Column<string>(type: "varchar(20)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_menus", x => x.id);
                table.ForeignKey(
                    name: "FK_menus_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "dbo",
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_menus_user_id_area_name",
            schema: "dbo",
            table: "menus",
            columns: new[] { "user_id", "area", "name" },
            unique: true);

        migrationBuilder.Sql("""
            IF USER_ID(N'gestor_app') IS NOT NULL
                GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.menus TO gestor_app;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "menus",
            schema: "dbo");

        migrationBuilder.AlterColumn<string>(
            name: "kind",
            schema: "dbo",
            table: "incomes",
            type: "varchar(20)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(40)",
            oldMaxLength: 40);
    }
}
