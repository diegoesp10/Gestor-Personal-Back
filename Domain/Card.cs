namespace GestorPersonal.Domain;

/// <summary>Tarjeta asociada a una cuenta: lo que se paga con ella sale de esa cuenta. Solo se guardan las cuatro últimas cifras.</summary>
public sealed class Card
{
    public long Id { get; init; }
    public required Guid UserId { get; init; }
    public required long AccountId { get; set; }
    public required string Name { get; set; }
    public string? LastDigits { get; set; }
}
