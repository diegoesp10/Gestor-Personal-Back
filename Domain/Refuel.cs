namespace GestorPersonal.Domain;

/// <summary>Datos de un repostaje pagado con Waylet. Amplía un gasto: lo pagado, ya descontado el ahorro, está en <see cref="Expense.Cents"/>.</summary>
public sealed class Refuel
{
    public long ExpenseId { get; init; }
    public required TimeOnly Time { get; init; }
    public required string Station { get; init; }

    /// <summary>Descuento aplicado al pagar. Incluye el saldo de repostajes anteriores que se haya gastado.</summary>
    public required long SavedCents { get; init; }

    /// <summary>Saldo generado para próximos repostajes. Al gastarlo aparece como ahorro: no deben sumarse.</summary>
    public required long EarnedCents { get; init; }
}
