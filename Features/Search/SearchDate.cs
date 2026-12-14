namespace GestorPersonal.Features.Search;

/// <summary>Fecha escrita en el buscador, entera o a medias: 14/12/2026, 2026-12-14, 12/2026 o 14/12.</summary>
public sealed record SearchDate(int? Day, int Month, int? Year)
{
    /// <summary>La fecha, o null si la palabra no lo es.</summary>
    public static SearchDate? Parse(string word)
    {
        var parts = word.Split('/', '-');
        if (parts.Length is < 2 or > 3 || parts.Any(p => p.Length is 0 or > 4 || !p.All(char.IsAsciiDigit))) return null;
        var n = Array.ConvertAll(parts, int.Parse);
        SearchDate? date = (parts.Length, parts[0].Length, parts[^1].Length) switch
        {
            (3, 4, <= 2) => new(n[2], n[1], n[0]),
            (3, <= 2, 4) => new(n[0], n[1], n[2]),
            (2, <= 2, 4) => new(null, n[0], n[1]),
            (2, <= 2, <= 2) => new(n[0], n[1], null),
            _ => null
        };
        return date is { Month: >= 1 and <= 12, Day: null or (>= 1 and <= 31) } ? date : null;
    }
}
