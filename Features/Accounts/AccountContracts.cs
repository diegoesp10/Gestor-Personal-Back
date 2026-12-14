using GestorPersonal.Domain;
using GestorPersonal.Features.Cards;
using GestorPersonal.Features.Validation;

namespace GestorPersonal.Features.Accounts;

/// <param name="LastDigits">Opcional. Solo las cuatro últimas cifras, nunca el número completo.</param>
public sealed record AccountRequest(AccountKind Kind, string? Name, string? LastDigits) : IValidated
{
    public void Validate(RequestErrors errors)
    {
        errors.Require(Enum.IsDefined(Kind), "kind", "El tipo de cuenta no es válido.");
        errors.NameAndDigits(Name, LastDigits);
    }
}

/// <param name="Cents">Dinero que hay ahora en la cuenta. Null para dejar de llevar su saldo.</param>
public sealed record BalanceRequest(long? Cents) : IValidated
{
    // Nueve cifras en euros, con céntimos, en positivo o en negativo.
    private const long MaxCents = 99_999_999_999;

    public void Validate(RequestErrors errors) =>
        errors.Require(Cents is null or (>= -MaxCents and <= MaxCents), "cents", "El saldo debe ser un número menor que 1.000.000.000 €.");
}

/// <param name="InCents">Suma de sus ingresos y de lo que llega de otras cuentas propias.</param>
/// <param name="OutCents">Suma de sus gastos, también los de sus tarjetas, sin contar dos veces lo que detalla un total de tarjeta, y de lo que pasa a otras cuentas propias.</param>
/// <param name="BalanceCents">Saldo actual. Null si el usuario no ha dicho cuánto tiene o si es un monedero.</param>
public sealed record AccountResponse(
    long Id, AccountKind Kind, string Name, string? LastDigits, long InCents, long OutCents, long? BalanceCents,
    int Incomes, int Expenses, int TransfersIn, int TransfersOut, List<CardResponse> Cards);

public sealed record AccountCreated(long Id);

/// <summary>Reglas comunes a cuentas y tarjetas.</summary>
public static class AccountRules
{
    public static void NameAndDigits(this RequestErrors errors, string? name, string? digits)
    {
        errors.Require(name?.Trim().Length is > 0 and <= 40 && !name.Any(char.IsControl), "name", "Escribe un nombre de hasta 40 caracteres.");
        errors.Require(digits is null || (digits.Length == 4 && digits.All(char.IsAsciiDigit)), "lastDigits", "Las últimas cifras deben ser cuatro números.");
    }
}
