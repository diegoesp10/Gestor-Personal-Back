namespace GestorPersonal.Features.Cards;

public sealed record CardRequest(string? Name, string? LastDigits)
{
    public bool IsValid() => Name?.Trim().Length is > 0 and <= 40
        && LastDigits is { Length: 4 } digits && digits.All(char.IsAsciiDigit);
}

public sealed record CardResponse(long Id, string Name, string LastDigits);
