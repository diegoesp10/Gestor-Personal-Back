namespace GestorPersonal.Features.Auth;

/// <summary>Evita el almacenamiento en caché y exige la cabecera propia en las escrituras (protección CSRF).</summary>
public sealed class RequestGuardMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Gestor";
    public const string HeaderValue = "1";

    public Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers.CacheControl = "no-store";
        if (HttpMethods.IsGet(context.Request.Method) || context.Request.Headers[HeaderName] == HeaderValue)
            return next(context);

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }
}
