using System.Collections.Frozen;

namespace GestorPersonal.Domain;

public static class ExpenseCategories
{
    public const string Card = "Tarjeta";
    public const string Fuel = "Gasolina";

    private static readonly FrozenSet<string> All = new[]
    {
        Card, "Comida", "Alquiler", "Internet", "Agua", "Energía",
        Fuel, "Ropa", "Ocio", "Transporte", "Salud", "Otros"
    }.ToFrozenSet(StringComparer.Ordinal);

    public static bool IsValid(string? category) => category is not null
        && (All.Contains(category) || (CustomCategory.IsValid(category) && !IsReserved(CustomCategory.NameOf(category))));

    /// <summary>Si una categoría propia no puede llamarse así, porque ya existe una de serie.</summary>
    public static bool IsReserved(string name) => All.Contains(name, StringComparer.OrdinalIgnoreCase);
}
