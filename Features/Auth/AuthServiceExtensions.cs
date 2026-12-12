using GestorPersonal.Domain;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;

namespace GestorPersonal.Features.Auth;

public static class AuthServiceExtensions
{
    public const string LoginRateLimit = "login";
    public const string SignupRateLimit = "signup";

    public static IServiceCollection AddGestorAuth(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<UserService>();
        services.AddSingleton<SignupGate>();
        services.AddHttpContextAccessor();
        services.AddScoped<CurrentUser>();
        services.AddDataProtection().UseEphemeralDataProtectionProvider();
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
        {
            options.Cookie.Name = "__Host-Gestor";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };
        });
        services.AddAuthorization();
        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddFixedWindowLimiter(LoginRateLimit, limit =>
            {
                limit.Window = TimeSpan.FromMinutes(1);
                limit.PermitLimit = 12;
            });
            // Más estricto: la respuesta es corta y no debe poder adivinarse probando.
            options.AddFixedWindowLimiter(SignupRateLimit, limit =>
            {
                limit.Window = TimeSpan.FromMinutes(10);
                limit.PermitLimit = 10;
            });
        });
    }
}
