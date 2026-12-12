using System.Collections.Frozen;

namespace GestorPersonal.Domain;

public static class ExpenseCategories
{
    public const string Card = "Tarjeta";
    public const string Food = "Comida";

    private static readonly FrozenSet<string> All = new[]
    {
        Card, Food, "Alquiler", "Internet", "Agua", "Energía", "Transporte", "Ocio", "Salud", "Otros"
    }.ToFrozenSet(StringComparer.Ordinal);

    public static bool IsValid(string? category) => category is not null && All.Contains(category);
}
