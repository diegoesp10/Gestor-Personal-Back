using GestorPersonal.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GestorPersonal.Features.Status;

public sealed record StatusResponse(string Api, string Database, double CheckMilliseconds);

public static class StatusEndpoints
{
    private const string Up = "Operativa";
    private const string Down = "Sin conexión";

    public static IServiceCollection AddGestorStatus(this IServiceCollection services)
    {
        services.AddHealthChecks().AddDbContextCheck<GestorDbContext>();
        return services;
    }

    public static void MapStatus(this IEndpointRouteBuilder app) =>
        app.MapGet("/api/status", CheckAsync)
            .WithTags("Estado")
            .WithSummary("Comprobar la API y la base de datos")
            .WithDescription("No requiere sesión. Devuelve 503 si la base de datos no responde.")
            .Produces<StatusResponse>()
            .Produces<StatusResponse>(StatusCodes.Status503ServiceUnavailable);

    private static async Task<JsonHttpResult<StatusResponse>> CheckAsync(HealthCheckService health, CancellationToken token)
    {
        var report = await health.CheckHealthAsync(token);
        var healthy = report.Status == HealthStatus.Healthy;
        return TypedResults.Json(
            new StatusResponse(Up, healthy ? Up : Down, Math.Round(report.TotalDuration.TotalMilliseconds, 1)),
            statusCode: healthy ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable);
    }
}
