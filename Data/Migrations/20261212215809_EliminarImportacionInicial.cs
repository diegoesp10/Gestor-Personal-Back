using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorPersonal.Data.Migrations;

/// <inheritdoc />
public partial class _20261212215809_EliminarImportacionInicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "metadata",
            schema: "dbo");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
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
    }
}
