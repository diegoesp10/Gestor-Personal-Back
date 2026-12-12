namespace GestorPersonal.Domain;

/// <summary>Tarjeta con la que se paga. Solo se guardan las cuatro últimas cifras, nunca el número completo.</summary>
public sealed class Card
{
    public long Id { get; init; }
    public required long UserId { get; init; }
    public required string Name { get; set; }
    public required string LastDigits { get; set; }
}
