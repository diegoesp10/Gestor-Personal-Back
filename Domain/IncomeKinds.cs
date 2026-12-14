using System.Collections.Frozen;
using System.Globalization;

namespace GestorPersonal.Domain;

/// <summary>Tipos de ingreso: los de serie, con el nombre que ve el usuario, y los propios.</summary>
public static class IncomeKinds
{
    private static readonly FrozenDictionary<string, string> Names = new Dictionary<string, string>
    {
        ["Payroll"] = "Nómina", ["Severance"] = "Finiquito", ["Unemployment"] = "Desempleo",
        ["Football"] = "Fútbol", ["Transfer"] = "Transferencia", ["Other"] = "Otros"
    }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>Clave guardada y nombre visible de cada tipo de serie.</summary>
    public static IReadOnlyDictionary<string, string> Labels => Names;

    private static readonly CompareInfo Compare = CultureInfo.InvariantCulture.CompareInfo;
    private const CompareOptions Loose = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

    public static bool IsValid(string? kind) => kind is not null
        && (Names.ContainsKey(kind) || (CustomCategory.IsValid(kind) && !IsReserved(CustomCategory.NameOf(kind))));

    /// <summary>Si un tipo propio no puede llamarse así, porque ya existe uno de serie.</summary>
    public static bool IsReserved(string name) => Names.Values.Contains(name, StringComparer.OrdinalIgnoreCase);

    /// <summary>Tipos de serie cuyo nombre empieza por un texto, sin distinguir mayúsculas ni tildes.</summary>
    public static IEnumerable<string> StartingWith(string text) =>
        Names.Where(n => Compare.IsPrefix(n.Value, text, Loose)).Select(n => n.Key);

    /// <summary>Tipos de serie cuyo nombre contiene un texto, sin distinguir mayúsculas ni tildes.</summary>
    public static IEnumerable<string> Containing(string text) =>
        Names.Where(n => Compare.IndexOf(n.Value, text, Loose) >= 0).Select(n => n.Key);
}
