using System.Linq.Expressions;

namespace GestorPersonal.Features.Search;

internal static class ExpressionExtensions
{
    /// <summary>Aplica <paramref name="next"/> al resultado de <paramref name="first"/>, en una sola expresión que EF Core sabe traducir.</summary>
    public static Expression<Func<T, TResult>> Then<T, TValue, TResult>(
        this Expression<Func<T, TValue>> first, Expression<Func<TValue, TResult>> next) =>
        Expression.Lambda<Func<T, TResult>>(new Replace(next.Parameters[0], first.Body).Visit(next.Body), first.Parameters);

    private sealed class Replace(ParameterExpression parameter, Expression value) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == parameter ? value : node;
    }
}
