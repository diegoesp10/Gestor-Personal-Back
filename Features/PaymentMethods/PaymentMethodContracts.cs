using GestorPersonal.Domain;

namespace GestorPersonal.Features.PaymentMethods;

public sealed record PaymentMethodRequest(PaymentMethodKind Kind, string? Name, string? LastDigits)
{
    public bool IsValid() => Enum.IsDefined(Kind)
        && Name?.Trim().Length is > 0 and <= 40
        && LastDigits is { Length: 4 } digits && digits.All(char.IsAsciiDigit);
}

public sealed record PaymentMethodResponse(long Id, PaymentMethodKind Kind, string Name, string LastDigits);
