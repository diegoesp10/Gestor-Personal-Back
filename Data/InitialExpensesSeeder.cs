using System.Text.Json;
using GestorPersonal.Domain;
using GestorPersonal.Features.Expenses;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Data;

/// <summary>
/// Importa una sola vez los gastos de datos/inicial.json, si existe. EF Core lo ejecuta al aplicar migraciones
/// (<c>dotnet ef database update</c>), así los datos personales no quedan escritos en ellas.
/// </summary>
internal static class InitialExpensesSeeder
{
    private const string SeedKey = "excel-v1";

    public static void Seed(DbContext db, string file)
    {
        // El archivo es personal y no está en el repositorio: sin él, la base empieza vacía.
        if (!File.Exists(file)) return;
        if (db.Set<SeedMarker>().Any(m => m.SeedKey == SeedKey)) return;

        var requests = JsonSerializer.Deserialize<ExpenseRequest[]>(File.ReadAllText(file), JsonSerializerOptions.Web) ?? [];
        if (!requests.All(r => r.IsValid())) throw new InvalidDataException("Registro inicial incorrecto.");

        db.AddRange(requests.Select(r => r.ToExpense(OriginOf(r.Category))));
        db.Add(new SeedMarker { SeedKey = SeedKey });
        db.SaveChanges();
    }

    private static string OriginOf(string category)
        => category is ExpenseCategories.Card or ExpenseCategories.Food ? "Hoja1" : "Hoja2";
}
