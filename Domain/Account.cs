using System.Text.Json.Serialization;

namespace GestorPersonal.Domain;

/// <summary>Dónde está el dinero: en un banco, en efectivo o en un monedero como Waylet, que solo dice con qué se pagó.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<AccountKind>))]
public enum AccountKind { Bank, Cash, Wallet }

/// <summary>
/// Cuenta del usuario. Es la raíz del dinero: todo gasto e ingreso pertenece a una, y cada tarjeta cuelga de la suya.
/// Solo se guardan las cuatro últimas cifras del IBAN, nunca el número completo.
/// </summary>
public sealed class Account
{
    public long Id { get; init; }
    public required Guid UserId { get; init; }
    public required AccountKind Kind { get; set; }
    public required string Name { get; set; }
    public string? LastDigits { get; set; }

    /// <summary>
    /// Dinero que había antes de los movimientos apuntados: sumándoles esto sale el saldo. Null si el usuario aún no ha dicho cuánto tiene.
    /// </summary>
    public long? OpeningCents { get; set; }

    /// <summary>Origen de los movimientos importados. Null en las cuentas creadas a mano.</summary>
    public string? Provider { get; init; }
    public string? ExternalId { get; init; }

    public List<Card> Cards { get; } = [];
}
