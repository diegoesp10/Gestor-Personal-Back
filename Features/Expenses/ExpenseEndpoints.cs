using GestorPersonal.Features.PaymentMethods;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Expenses;

public static class ExpenseEndpoints
{
    public static void MapExpenses(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/expenses")
            .WithTags("Gastos")
            .RequireAuthorization()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapGet("", ListAsync).WithSummary("Listar los gastos");
        group.MapPost("", CreateAsync).WithSummary("Crear un gasto");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Editar un gasto");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar un gasto definitivamente");
    }

    private static Task<List<ExpenseResponse>> ListAsync(ExpenseService service, CancellationToken token) =>
        service.ListAsync(token);

    private static async Task<Results<Ok<ExpenseCreated>, BadRequest>> CreateAsync(
        ExpenseRequest request, ExpenseService service, PaymentMethodService methods, CancellationToken token)
    {
        if (!await IsAcceptableAsync(request, methods, token)) return TypedResults.BadRequest();
        return TypedResults.Ok(new ExpenseCreated(await service.CreateAsync(request, token)));
    }

    private static async Task<Results<NoContent, BadRequest, NotFound>> UpdateAsync(
        long id, ExpenseRequest request, ExpenseService service, PaymentMethodService methods, CancellationToken token)
    {
        if (!await IsAcceptableAsync(request, methods, token)) return TypedResults.BadRequest();
        return await service.UpdateAsync(id, request, token) ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(
        long id, ExpenseService service, CancellationToken token) =>
        await service.DeleteAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<bool> IsAcceptableAsync(
        ExpenseRequest request, PaymentMethodService methods, CancellationToken token) =>
        request.IsValid() && (request.PaymentMethodId is not { } methodId || await methods.ExistsAsync(methodId, token));
}
