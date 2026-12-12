namespace GestorPersonal.Domain;

public sealed class Expense
{
    public long Id { get; init; }
    public required long UserId { get; init; }
    public DateOnly Date { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required string Category { get; set; }
    public long Cents { get; set; }
    public bool Included { get; set; }

    /// <summary>Compartido al 50 % con la pareja. Si no, es 100 % del usuario.</summary>
    public bool Shared { get; set; }

    public required string Origin { get; init; }

    /// <summary>Tarjeta o cuenta con la que se pagó; null si está sin asignar.</summary>
    public long? PaymentMethodId { get; set; }

    public long? AccountId { get; init; }
    public string? ExternalId { get; init; }
}
