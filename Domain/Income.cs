namespace GestorPersonal.Domain;

/// <summary>Dinero que entra: nóminas, finiquitos, desempleo, fútbol, transferencias de otra persona u otros. Es independiente de los gastos.</summary>
public sealed class Income
{
    public long Id { get; init; }
    public required Guid UserId { get; init; }
    public DateOnly Date { get; set; }
    /// <summary>Uno de <see cref="IncomeKinds"/>.</summary>
    public required string Kind { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }

    /// <summary>Importe neto, lo que llega a la cuenta.</summary>
    public long Cents { get; set; }

    /// <summary>Cuenta en la que entra: un banco o el efectivo.</summary>
    public required long AccountId { get; set; }
}
