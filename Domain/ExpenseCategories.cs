using System.Collections.Frozen;

namespace GestorPersonal.Domain;

public static class ExpenseCategories
{
    public const string Card = "Tarjeta";

    private static readonly FrozenSet<string> All = new[]
    {
        Card, "Comida", "Alquiler", "Internet", "Agua", "Energía",
        "Ropa", "Ocio", "Transporte", "Salud", "Otros"
    }.ToFrozenSet(StringComparer.Ordinal);

    public static bool IsValid(string? category) => category is not null && All.Contains(category);
}
