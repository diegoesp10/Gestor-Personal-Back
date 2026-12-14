namespace GestorPersonal.Domain;

/// <summary>
/// Dinero que el usuario pasa de una de sus cuentas a otra. Cambia los saldos, pero no es un ingreso ni un gasto: el dinero ya era suyo.
/// </summary>
public sealed class Transfer
{
    public long Id { get; init; }
    public required Guid UserId { get; init; }
    public DateOnly Date { get; set; }
    public long Cents { get; set; }
    public string? Description { get; set; }

    /// <summary>Cuenta de la que sale. Null si es una del usuario que no está en la aplicación.</summary>
    public long? FromAccountId { get; set; }
    /// <summary>Cuenta a la que llega. Null si es una del usuario que no está en la aplicación.</summary>
    public long? ToAccountId { get; set; }
}
