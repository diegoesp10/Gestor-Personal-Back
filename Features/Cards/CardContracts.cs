using GestorPersonal.Domain;
using GestorPersonal.Features.Accounts;
using GestorPersonal.Features.Validation;

namespace GestorPersonal.Features.Cards;

/// <param name="AccountId">Cuenta de la que sale lo que se paga con ella.</param>
/// <param name="LastDigits">Opcional. Solo las cuatro últimas cifras, nunca el número completo.</param>
public sealed record CardRequest(long AccountId, string? Name, string? LastDigits) : IValidated
{
    public void Validate(RequestErrors errors) => errors.NameAndDigits(Name, LastDigits);
}

public sealed record CardResponse(long Id, long AccountId, string Name, string? LastDigits)
{
    public static CardResponse From(Card card) => new(card.Id, card.AccountId, card.Name, card.LastDigits);
}
