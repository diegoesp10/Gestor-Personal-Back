using System.Linq.Expressions;
using GestorPersonal.Domain;

namespace GestorPersonal.Features.Search;

/// <summary>Columna por la que se ordena. <see cref="Type"/> es la categoría del gasto o el tipo del ingreso.</summary>
public enum SearchSort { Date, Title, Type, Amount }

/// <summary>Orden de los resultados. De serie, lo más reciente primero; a igualdad, siempre desempata la fecha.</summary>
public sealed record SearchOrder(SearchSort By, bool Descending)
{
    public static SearchOrder From(SearchSort? by, bool? descending) => new(by ?? SearchSort.Date, descending ?? true);

    public bool IsValid() => Enum.IsDefined(By);

    /// <param name="type">Categoría o tipo tal como se guarda. Se ordena por el nombre que ve el usuario.</param>
    public IOrderedQueryable<T> Apply<T>(IQueryable<T> movements, Expression<Func<T, DateOnly>> date, Expression<Func<T, string>> title,
        Expression<Func<T, string>> type, Expression<Func<T, long>> cents) => By switch
    {
        SearchSort.Title => Sort(movements, title).ThenByDescending(date),
        SearchSort.Type => Sort(movements, type.Then(TypeLabel)).ThenByDescending(date),
        SearchSort.Amount => Sort(movements, cents).ThenByDescending(date),
        _ => Sort(movements, date)
    };

    private IOrderedQueryable<T> Sort<T, TKey>(IQueryable<T> movements, Expression<Func<T, TKey>> key) =>
        Descending ? movements.OrderByDescending(key) : movements.OrderBy(key);

    private static readonly Expression<Func<string, string>> TypeLabel = MakeTypeLabel();

    /// <summary>Nombre visible: el de serie si lo guardado es una clave y, en los propios, sin «Otros: ».</summary>
    private static Expression<Func<string, string>> MakeTypeLabel()
    {
        Expression<Func<string, string>> label = type =>
            type.StartsWith(CustomCategory.Prefix) ? type.Substring(CustomCategory.Prefix.Length) : type;
        var value = label.Parameters[0];
        var body = IncomeKinds.Labels.Append(new(ExpenseCategories.Card, "Total de tarjeta")).Aggregate(label.Body, (rest, name) =>
            Expression.Condition(Expression.Equal(value, Expression.Constant(name.Key)), Expression.Constant(name.Value), rest));
        return Expression.Lambda<Func<string, string>>(body, value);
    }
}
