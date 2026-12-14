using System.Text.Json;
using System.Text.Json.Serialization;

namespace GestorPersonal.Features.Validation;

public static class ValidationExtensions
{
    /// <summary>Lectura estricta: los números no pueden venir como texto y no se aceptan datos desconocidos.</summary>
    public static readonly JsonSerializerOptions StrictJson = MakeStrict(new(JsonSerializerDefaults.Web));

    public static IServiceCollection AddGestorValidation(this IServiceCollection services) => services
        .AddProblemDetails()
        .AddExceptionHandler<InvalidRequestHandler>()
        .ConfigureHttpJsonOptions(options => MakeStrict(options.SerializerOptions))
        // Así también se explica el motivo fuera de desarrollo, en vez de responder sin contenido.
        .Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

    /// <summary>Revisa los datos de cada petición del grupo antes de ejecutar el endpoint.</summary>
    public static RouteGroupBuilder ValidateRequests(this RouteGroupBuilder group)
    {
        group.AddEndpointFilter(async (context, next) =>
        {
            // Lo que se guarda va en el cuerpo: los datos en la dirección quedarían en registros e historiales.
            var request = context.HttpContext.Request;
            if (request.QueryString.HasValue && (HttpMethods.IsPost(request.Method) || HttpMethods.IsPut(request.Method)))
                return RequestErrors.Of("query", "No se admiten datos en la dirección al guardar.");
            return RequestErrors.Check(context.Arguments.OfType<IValidated>()) ?? await next(context);
        });
        return group.ProducesValidationProblem();
    }

    private static JsonSerializerOptions MakeStrict(JsonSerializerOptions options)
    {
        options.NumberHandling = JsonNumberHandling.Strict;
        options.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
        return options;
    }
}
