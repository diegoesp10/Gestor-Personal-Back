using GestorPersonal.Domain;
using GestorPersonal.Features.Search;
using GestorPersonal.Features.Validation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Features;
using System.Text.Json;

namespace GestorPersonal.Features.Expenses;

public static class ExpenseEndpoints
{
    public static void MapExpenses(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/expenses")
            .WithTags("Gastos")
            .RequireAuthorization()
            .ValidateRequests()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapGet("", ListAsync).WithSummary("Listar los gastos");
        group.MapGet("/search", SearchAsync).WithSummary("Buscar gastos por páginas")
            .WithDescription("`q` admite palabras, importes y hashtags de tipo: `luz #energía`. Cada palabra debe aparecer en el gasto.");
        group.MapGet("/search/groups", GroupAsync).WithSummary("Buscar gastos agrupados por día, mes o año");
        group.MapPost("", CreateAsync).WithSummary("Crear un gasto");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Editar un gasto");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar un gasto definitivamente");
        group.MapPost("/with-receipts", SaveWithReceiptsAsync).WithSummary("Crear un gasto con tickets");
        group.MapPut("/{id:long}/with-receipts", SaveWithReceiptsAsync).WithSummary("Editar un gasto y sus tickets");
        group.MapGet("/{id:long}/receipts/{receiptId:long}", GetFileAsync).WithSummary("Abrir un ticket propio");
    }

    private static async Task<IResult> SaveWithReceiptsAsync(HttpRequest request, ExpenseService service,
        PaymentSource source, CancellationToken token)
    {
        if (request.ContentLength > ReceiptInput.RequestLimit) return Results.StatusCode(413);
        if (request.HttpContext.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } limit)
            limit.MaxRequestBodySize = ReceiptInput.RequestLimit;
        try
        {
            var input = await ReceiptInput.ReadAsync(request, token);
            if (RequestErrors.Check(input.Expense) is { } invalid) return invalid;
            if (await source.ResolveAsync(input.Expense, token) is not { } expense) return PaymentSource.Unknown;
            input = input with { Expense = expense };
            if (HttpMethods.IsPost(request.Method))
            {
                if (input.Remove.Length != 0) return Results.BadRequest();
                return Results.Ok(new ExpenseCreated(await service.CreateAsync(input.Expense, token, input.Add)));
            }
            if (!long.TryParse(request.RouteValues["id"]?.ToString(), out var id)) return Results.BadRequest();
            return await service.UpdateWithReceiptsAsync(id, input, token) ? Results.NoContent() : Results.NotFound();
        }
        catch (JsonException ex)
        {
            return Results.Problem(InvalidRequestHandler.FromJson(ex));
        }
        catch (Exception ex) when (ex is InvalidDataException or UriFormatException)
        {
            return RequestErrors.Of("receipts", "Revisa los tickets, sus formatos y sus tamaños. Si han cambiado, actualiza la página.");
        }
    }

    private static async Task<IResult> GetFileAsync(long id, long receiptId, ExpenseService service,
        HttpResponse response, CancellationToken token)
    {
        var file = await service.GetFileAsync(id, receiptId, token);
        if (file?.Content is null) return Results.NotFound();
        response.Headers.XContentTypeOptions = "nosniff";
        response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
        response.Headers.ContentDisposition = "inline; filename*=UTF-8''" + Uri.EscapeDataString(file.Name);
        return Results.File(file.Content, file.ContentType);
    }

    private static Task<List<ExpenseResponse>> ListAsync(ExpenseService service, CancellationToken token) =>
        service.ListAsync(token);

    private static async Task<Ok<SearchPage<ExpenseFound>>> SearchAsync(
        [AsParameters] ExpenseSearch search, ExpenseSearchService service, CancellationToken token) =>
        TypedResults.Ok(await service.SearchAsync(search, token));

    private static async Task<Results<Ok<SearchPage<ExpenseGroup>>, ValidationProblem>> GroupAsync(
        [AsParameters] ExpenseSearch search, ExpenseGrouping by, ExpenseSearchService service, CancellationToken token) =>
        Enum.IsDefined(by) ? TypedResults.Ok(await service.GroupAsync(search, by, token)) : RequestErrors.Of("by", "La agrupación no es válida.");

    private static async Task<Results<Ok<ExpenseCreated>, ValidationProblem>> CreateAsync(
        ExpenseRequest request, ExpenseService service, PaymentSource source, CancellationToken token)
    {
        if (await source.ResolveAsync(request, token) is not { } expense) return PaymentSource.Unknown;
        return TypedResults.Ok(new ExpenseCreated(await service.CreateAsync(expense, token)));
    }

    private static async Task<Results<NoContent, ValidationProblem, NotFound>> UpdateAsync(
        long id, ExpenseRequest request, ExpenseService service, PaymentSource source, CancellationToken token)
    {
        if (await source.ResolveAsync(request, token) is not { } expense) return PaymentSource.Unknown;
        return await service.UpdateAsync(id, expense, token) ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(
        long id, ExpenseService service, CancellationToken token) =>
        await service.DeleteAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();
}
