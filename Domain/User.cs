namespace GestorPersonal.Domain;

public sealed class User
{
    public long Id { get; init; }
    public required string Username { get; init; }

    /// <summary>Hash con sal (PBKDF2) en el formato de <c>PasswordHasher</c>. La contraseña nunca se guarda.</summary>
    public string PasswordHash { get; set; } = "";

    public DateTimeOffset CreatedAt { get; init; }
}
