using System.Security.Claims;
using GestorPersonal.Domain;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Auth;

public static class AuthEndpoints
{
    public static void MapAuth(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api").WithTags("Sesión");

        group.MapPost("/signup/check", (SignupCheckRequest request, SignupGate gate) =>
                gate.Opens(request.Answer) ? Results.NoContent() : Results.StatusCode(StatusCodes.Status403Forbidden))
            .WithSummary("Comprobar la respuesta que permite crear usuarios")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status429TooManyRequests)
            .RequireRateLimiting(AuthServiceExtensions.SignupRateLimit);

        group.MapPost("/signup", SignupAsync)
            .WithSummary("Crear un usuario e iniciar su sesión")
            .WithDescription("Exige la respuesta secreta. Contraseña de 12 a 128 caracteres.")
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status429TooManyRequests)
            .RequireRateLimiting(AuthServiceExtensions.SignupRateLimit);

        group.MapPost("/login", LoginAsync)
            .WithSummary("Iniciar sesión")
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status429TooManyRequests)
            .RequireRateLimiting(AuthServiceExtensions.LoginRateLimit);

        group.MapPost("/logout", (Delegate)LogoutAsync).WithSummary("Cerrar sesión");

        group.MapGet("/session", (ClaimsPrincipal user) => TypedResults.Ok(new SessionResponse(user.Identity!.Name!)))
            .WithSummary("Consultar el usuario de la sesión")
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
    }

    private static async Task<Results<Ok<SessionResponse>, StatusCodeHttpResult, BadRequest, Conflict>> SignupAsync(
        SignupRequest request, SignupGate gate, UserService users, HttpContext context, CancellationToken token)
    {
        if (!gate.Opens(request.Answer)) return TypedResults.StatusCode(StatusCodes.Status403Forbidden);
        if (!request.IsValid()) return TypedResults.BadRequest();
        var user = await users.CreateAsync(request.Username!, request.Password!, token);
        return user is null ? TypedResults.Conflict() : TypedResults.Ok(await SignInAsync(context, user));
    }

    private static async Task<Results<Ok<SessionResponse>, UnauthorizedHttpResult>> LoginAsync(
        LoginRequest request, UserService users, HttpContext context, CancellationToken token)
    {
        var user = await users.AuthenticateAsync(request.Username, request.Password, token);
        return user is null ? TypedResults.Unauthorized() : TypedResults.Ok(await SignInAsync(context, user));
    }

    private static async Task<NoContent> LogoutAsync(HttpContext context)
    {
        await context.SignOutAsync();
        return TypedResults.NoContent();
    }

    private static async Task<SessionResponse> SignInAsync(HttpContext context, User user)
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.Username)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await context.SignInAsync(new ClaimsPrincipal(identity));
        return new SessionResponse(user.Username);
    }
}
