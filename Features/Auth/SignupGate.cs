using System.Security.Cryptography;
using System.Text;

namespace GestorPersonal.Features.Auth;

/// <summary>
/// Protege el alta de usuarios con una respuesta secreta (<c>Signup:Answer</c>, en secrets.json o variable de entorno).
/// Sin respuesta configurada no se pueden crear usuarios.
/// </summary>
public sealed class SignupGate(IConfiguration configuration)
{
    private readonly byte[]? _hash = configuration["Signup:Answer"] is { } answer && !string.IsNullOrWhiteSpace(answer)
        ? Hash(answer)
        : null;

    public bool Opens(string? answer) => _hash is not null && CryptographicOperations.FixedTimeEquals(_hash, Hash(answer ?? ""));

    // Sin distinguir mayúsculas ni espacios alrededor.
    private static byte[] Hash(string answer) => SHA256.HashData(Encoding.UTF8.GetBytes(answer.Trim().ToLowerInvariant()));
}
