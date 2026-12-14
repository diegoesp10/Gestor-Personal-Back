using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Search;

/// <summary>Página pedida, desde cero. <see cref="Around"/> pide la que contiene un movimiento concreto.</summary>
public sealed record PageRequest(int Index, int Size, long? Around)
{
    public const int DefaultSize = 8;
    public const int MaxSize = 200;

    public static PageRequest From(int? page, int? size, long? around) => new(page ?? 0, size ?? DefaultSize, around);

    public bool IsValid() => Index is >= 0 and <= 1_000_000 && Size is > 0 and <= MaxSize;

    /// <summary>Página que se devuelve: la del elemento en <paramref name="position"/> o, sin él, la pedida sin pasarse de la última.</summary>
    public int Resolve(int count, int? position) =>
        position is { } found ? found / Size : Math.Min(Index, Math.Max(0, (count - 1) / Size));
}

/// <param name="Page">Página devuelta, desde cero.</param>
/// <param name="Count">Movimientos encontrados en total, no solo en esta página.</param>
/// <param name="Pages">Número de páginas, al menos una.</param>
/// <param name="Cents">Suma de todo lo encontrado.</param>
public sealed record SearchPage<T>(List<T> Items, int Page, int Pages, int Count, long Cents)
{
    public static int PagesFor(int count, int size) => Math.Max(1, (count + size - 1) / size);
}

public static class PageQueryExtensions
{
    /// <summary>Puesto de un movimiento entre los ya ordenados, o null si no está. Solo se leen los identificadores.</summary>
    public static async Task<int?> PositionAsync(this IQueryable<long> ids, long? id, CancellationToken token)
    {
        if (id is null) return null;
        var position = (await ids.ToListAsync(token)).IndexOf(id.Value);
        return position < 0 ? null : position;
    }
}
