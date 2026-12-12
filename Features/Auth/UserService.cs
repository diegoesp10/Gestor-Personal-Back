using System.Data;
using GestorPersonal.Data;
using GestorPersonal.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Auth;

public sealed class UserService(GestorDbContext db, IPasswordHasher<User> hasher, TimeProvider clock)
{
    // Se verifica cuando el usuario no existe, para que la respuesta tarde lo mismo y no lo delate.
    private static readonly User Unknown = new() { Username = "" };
    private static readonly string UnknownHash = new PasswordHasher<User>().HashPassword(Unknown, Guid.NewGuid().ToString());

    public async Task<bool> NeedsSetupAsync(CancellationToken token) => !await db.Users.AnyAsync(token);

    /// <summary>Crea el primer usuario. Devuelve null si ya hay alguno.</summary>
    public async Task<User?> CreateFirstAsync(string username, string password, CancellationToken token)
    {
        var user = new User { Username = username.Trim(), CreatedAt = clock.GetUtcNow() };
        user.PasswordHash = hasher.HashPassword(user, password);

        // Serializable: dos altas simultáneas no pueden ver la tabla vacía a la vez.
        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
            if (await db.Users.AnyAsync(token)) return null;

            db.Add(user);
            await db.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
            return user;
        });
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
