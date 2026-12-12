using GestorPersonal.Data;
using GestorPersonal.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Auth;

public sealed class UserService(GestorDbContext db, IPasswordHasher<User> hasher, TimeProvider clock)
{
    // Errores de SQL Server al repetir un valor único.
    private const int DuplicateKey = 2601;
    private const int UniqueConstraint = 2627;

    // Se verifica cuando el usuario no existe, para que la respuesta tarde lo mismo y no lo delate.
    private static readonly User Unknown = new() { Username = "" };
    private static readonly string UnknownHash = new PasswordHasher<User>().HashPassword(Unknown, Guid.NewGuid().ToString());

    /// <summary>Crea un usuario. Devuelve null si el nombre ya existe.</summary>
    public async Task<User?> CreateAsync(string username, string password, CancellationToken token)
    {
        var user = new User { Username = username.Trim(), CreatedAt = clock.GetUtcNow() };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Add(user);
        try
        {
            await db.SaveChangesAsync(token);
            return user;
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: DuplicateKey or UniqueConstraint })
        {
            return null;
        }
    }

    public async Task<User?> AuthenticateAsync(string? username, string? password, CancellationToken token)
    {
        var name = username?.Trim() ?? "";
        var user = await db.Users.SingleOrDefaultAsync(u => u.Username == name, token);
        var result = hasher.VerifyHashedPassword(user ?? Unknown, user?.PasswordHash ?? UnknownHash, password ?? "");
        if (user is null || result == PasswordVerificationResult.Failed) return null;

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, password!);
            await db.SaveChangesAsync(token);
        }
        return user;
    }
}
