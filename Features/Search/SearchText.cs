namespace GestorPersonal.Features.Search;

/// <summary>Texto del buscador, separado en palabras y en hashtags de tipo. «luz #energía» son una palabra y un tipo.</summary>
/// <param name="Words">Cada una debe aparecer en algún dato del movimiento.</param>
/// <param name="Tags">El movimiento debe ser de uno de estos tipos. Basta con el principio del nombre.</param>
public sealed record SearchText(string[] Words, string[] Tags)
{
    public const int MaxLength = 100;

    /// <summary>Intercalación que no distingue mayúsculas ni tildes: «nomina» encuentra «Nómina».</summary>
    public const string Collation = "Modern_Spanish_CI_AI";
    public const string Escape = "\\";

    public static SearchText Parse(string? text)
    {
        var terms = (text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return new(
            [.. terms.Where(t => t[0] != '#').Distinct()],
            [.. terms.Where(t => t[0] == '#').Select(t => t[1..]).Where(t => t.Length > 0).Distinct()]);
    }

    /// <summary>Patrón LIKE para un texto en cualquier posición.</summary>
    public static string Containing(string word) => "%" + Literal(word) + "%";

    /// <summary>Patrón LIKE para un nombre que empieza por el hashtag. El guion vale por un espacio: «#material-escolar».</summary>
    public static string StartingWith(string tag) => Literal(tag).Replace('-', '_') + "%";

    /// <summary>Céntimos si la palabra es un importe, como «45,50». Si no, null.</summary>
    public static long? Amount(string word)
    {
        var parts = word.TrimEnd('€').Split(',', '.');
        if (parts.Length > 2 || parts.Any(p => p.Length is 0 or > 7 || !p.All(char.IsAsciiDigit))) return null;
        if (parts.Length == 1) return long.Parse(parts[0]) * 100;
        return parts[1].Length > 2 ? null : long.Parse(parts[0]) * 100 + long.Parse(parts[1].PadRight(2, '0'));
    }

    private static string Literal(string text) => text
        .Replace(Escape, Escape + Escape).Replace("%", Escape + "%").Replace("_", Escape + "_").Replace("[", Escape + "[");
}
