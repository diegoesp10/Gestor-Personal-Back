using System.Text.Json.Serialization;

namespace GestorPersonal.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<PaymentMethodKind>))]
public enum PaymentMethodKind { Card, Account }

/// <summary>
/// Tarjeta o cuenta de banco con la que se paga. Solo se guardan las cuatro últimas cifras, nunca el número completo.
/// No es la conexión con el banco: de eso se ocupa <see cref="Account"/>.
/// </summary>
public sealed class PaymentMethod
{
    public long Id { get; init; }
    public required long UserId { get; init; }
    public required PaymentMethodKind Kind { get; set; }
    public required string Name { get; set; }
    public required string LastDigits { get; set; }
}
