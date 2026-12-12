using GestorPersonal.Features.Auth;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace GestorPersonal.Documentation;

/// <summary>Referencia visual de la API. Solo se publica en desarrollo.</summary>
public static class ApiDocumentationExtensions
{
    private const string DocsPath = "/docs";

    public static IServiceCollection AddGestorDocumentation(this IServiceCollection services) =>
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "GestorPersonal API";
                document.Info.Description =
                    "API de gastos personales. Ejecuta primero **Iniciar sesión**: el navegador guarda la cookie " +
                    "y podrás probar el resto de endpoints. Los importes van en céntimos.";
                return Task.CompletedTask;
            });
            options.AddOperationTransformer((operation, context, _) =>
            {
                if (!HttpMethods.IsGet(context.Description.HttpMethod ?? HttpMethods.Get))
                    AddGuardHeader(operation);
                return Task.CompletedTask;
            });
        });

    public static void MapGestorDocumentation(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment()) return;

        app.MapOpenApi();
        app.MapScalarApiReference(DocsPath, options => options
            .WithTitle("GestorPersonal API")
            .WithTheme(ScalarTheme.Purple)
            .WithDefaultHttpClient(ScalarTarget.JavaScript, ScalarClient.Fetch)
            .ExpandAllTags()
            // Todo se sirve en local: sin fuentes externas, telemetría ni servicios de Scalar.
            .DisableDefaultFonts()
            .DisableTelemetry()
            .DisableAgent()
            .DisableMcp()
            .HideClientButton()
            .HideDeveloperTools());
        app.MapGet("/", () => TypedResults.Redirect(DocsPath)).ExcludeFromDescription();
    }

    // RequestGuardMiddleware rechaza las escrituras sin esta cabecera.
    private static void AddGuardHeader(OpenApiOperation operation)
    {
        operation.Parameters ??= [];
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = RequestGuardMiddleware.HeaderName,
            In = ParameterLocation.Header,
            Required = true,
            Description = "Protección CSRF. Siempre 1.",
            Example = RequestGuardMiddleware.HeaderValue,
            Schema = new OpenApiSchema { Type = JsonSchemaType.String, Default = RequestGuardMiddleware.HeaderValue }
        });
    }
}
