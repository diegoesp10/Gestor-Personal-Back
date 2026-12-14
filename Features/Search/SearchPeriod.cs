using System.Linq.Expressions;

namespace GestorPersonal.Features.Search;

/// <summary>Fechas de los movimientos. Sin alguna parte no se filtra por ella: solo el mes 12 son todos los diciembres.</summary>
/// <param name="From">Primer día, incluido.</param>
/// <param name="To">Último día, incluido.</param>
public sealed record SearchPeriod(int? Year, int? Month, int? Day, DateOnly? From, DateOnly? To)
{
    public bool IsValid() => IsYear(Year) && Month is null or (>= 1 and <= 12) && Day is null or (>= 1 and <= 31)
        && IsYear(From?.Year) && IsYear(To?.Year) && !(From > To);

    /// <param name="date">La fecha de cada movimiento.</param>
    public IQueryable<T> Filter<T>(IQueryable<T> movements, Expression<Func<T, DateOnly>> date)
    {
        if (Year is { } year) movements = movements.Where(date.Then(d => d.Year == year));
        if (Month is { } month) movements = movements.Where(date.Then(d => d.Month == month));
        if (Day is { } day) movements = movements.Where(date.Then(d => d.Day == day));
        if (From is { } from) movements = movements.Where(date.Then(d => d >= from));
        if (To is { } to) movements = movements.Where(date.Then(d => d <= to));
        return movements;
    }

    private static bool IsYear(int? year) => year is null or (>= 1900 and <= 2100);
}
