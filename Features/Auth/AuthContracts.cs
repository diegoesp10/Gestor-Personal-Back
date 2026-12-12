namespace GestorPersonal.Features.Auth;

public sealed record LoginRequest(string? Username, string? Password);

public sealed record SetupRequest(string? Username, string? Password)
{
    public const int MinimumPasswordLength = 12;

    public bool IsValid() => Username?.Trim().Length is >= 3 and <= 50
        && !string.IsNullOrWhiteSpace(Password)
        && Password.Length is >= MinimumPasswordLength and <= 128;
}

public sealed record SetupStatus(bool Required);

public sealed record SessionResponse(string Username);
