namespace GestorPersonal.Domain;

public sealed class Expense
{
    public List<ExpenseReceipt> Receipts { get; } = [];
    public long Id { get; init; }
    public required Guid UserId { get; init; }
    public DateOnly Date { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required string Category { get; set; }
    public long Cents { get; set; }
    /// <summary>Ya está dentro del total mensual de su tarjeta: lo detalla, no se suma aparte.</summary>
    public bool Included { get; set; }

    /// <summary>Gasto compartido con otra persona. Solo sirve para buscarlo y filtrarlo: siempre cuenta entero.</summary>
    public bool Shared { get; set; }

    public required string Origin { get; init; }

    /// <summary>Cuenta de la que sale el dinero. Si se pagó con tarjeta, es la cuenta de la tarjeta.</summary>
    public required long AccountId { get; set; }

    /// <summary>Tarjeta con la que se pagó. Null si se pagó directamente desde la cuenta o en efectivo.</summary>
    public long? CardId { get; set; }

    public string? ExternalId { get; init; }

    /// <summary>Solo en los repostajes importados de Waylet.</summary>
    public Refuel? Refuel { get; init; }
}
