using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Validation;

/// <summary>Datos de una petición que comprueban sus propias reglas. <see cref="ValidationExtensions.ValidateRequests"/> los revisa antes del endpoint.</summary>
public interface IValidated
{
    void Validate(RequestErrors errors);
}

/// <summary>Lo que falla en una petición, por campo y con un texto que se puede enseñar al usuario.</summary>
public sealed class RequestErrors
{
    private const string Title = "Hay datos que no son válidos.";
    private readonly Dictionary<string, string[]> byField = [];

    /// <summary>Anota <paramref name="message"/> si no se cumple la regla. De cada campo solo cuenta el primer fallo.</summary>
    public void Require(bool rule, string field, string message)
    {
        if (!rule) byField.TryAdd(field, [message]);
    }

    /// <summary>Respuesta 400 con lo que falla, o null si todo es correcto.</summary>
    public static ValidationProblem? Check(params IEnumerable<IValidated> requests)
    {
        var errors = new RequestErrors();
        foreach (var request in requests) request.Validate(errors);
        return errors.byField.Count == 0 ? null : TypedResults.ValidationProblem(errors.byField, title: Title);
    }

    /// <summary>Respuesta 400 por un solo campo.</summary>
    public static ValidationProblem Of(string field, string message) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]> { [field] = [message] }, title: Title);
}
