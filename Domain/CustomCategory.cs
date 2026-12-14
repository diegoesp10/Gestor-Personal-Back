namespace GestorPersonal.Domain;

/// <summary>Categoría con nombre propio del usuario, para gastos e ingresos. Se guarda como «Otros: nombre».</summary>
public static class CustomCategory
{
    public const int MaxLength = 40;
    public const int MaxNameLength = MaxLength - 7;
    public const string Prefix = "Otros: ";

    public static string For(string name) => Prefix + name;

    public static bool IsValid(string value) =>
        value.StartsWith(Prefix, StringComparison.Ordinal) && IsValidName(value[Prefix.Length..]);

    public static bool IsValidName(string? name) =>
        name?.Length is > 0 and <= MaxNameLength && name == name.Trim() && !name.Any(char.IsControl);

    public static string NameOf(string value) => value[Prefix.Length..];
}
