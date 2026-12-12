namespace GestorPersonal.Features.Auth;

public sealed record LoginRequest(string? Username, string? Password);

public sealed record SignupCheckRequest(string? Answer);

public sealed record SignupRequest(string? Answer, string? Username, string? Password)
{
    public const int MinimumPasswordLength = 12;

    public bool IsValid() => Username?.Trim().Length is >= 3 and <= 50
        && !string.IsNullOrWhiteSpace(Password)
        && Password.Length is >= MinimumPasswordLength and <= 128;
}

public sealed record SessionResponse(string Username);
