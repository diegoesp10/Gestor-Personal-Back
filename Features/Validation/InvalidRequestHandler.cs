using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GestorPersonal.Features.Validation;

/// <summary>
/// Responde a los datos que no se pueden leer: texto donde va un número, JSON mal escrito, datos que sobran o parámetros de otro tipo.
/// Conserva el código de error (400, 413 o 415) y explica el motivo sin dar detalles internos.
/// </summary>
internal sealed class InvalidRequestHandler : IExceptionHandler
{
    private const string Unreadable = "Los datos enviados no tienen el formato correcto.";

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken token)
    {
        if (exception is not BadHttpRequestException invalid) return false;

        ProblemDetails problem = invalid switch
        {
            { StatusCode: StatusCodes.Status413PayloadTooLarge } => new() { Title = "Los datos enviados son demasiado grandes." },
            { StatusCode: StatusCodes.Status415UnsupportedMediaType } => new() { Title = "Los datos deben enviarse en formato JSON." },
            { InnerException: JsonException json } => FromJson(json),
            _ => new() { Title = Unreadable }
        };
        problem.Status = invalid.StatusCode;
        context.Response.StatusCode = invalid.StatusCode;
        await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null, "application/problem+json", token);
        return true;
    }

    public static HttpValidationProblemDetails FromJson(JsonException exception)
    {
        var field = exception.Path?.Split('.')[^1] ?? "";
        return new(new Dictionary<string, string[]> { [field is "$" ? "" : field] = [MessageFor(field)] }) { Title = Unreadable };
    }

    private static string MessageFor(string field) => field switch
    {
        "cents" => "El importe debe ser un número.",
        "date" => "La fecha no es válida.",
        "title" => "El concepto debe ser un texto.",
        "name" => "El nombre debe ser un texto.",
        "description" => "La descripción debe ser un texto.",
        "accountId" or "fromAccountId" or "toAccountId" => "La cuenta no es válida.",
        "cardId" => "La tarjeta no es válida.",
        _ => Unreadable
    };
}
