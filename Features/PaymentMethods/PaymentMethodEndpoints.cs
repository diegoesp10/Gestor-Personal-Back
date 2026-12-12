using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.PaymentMethods;

public static class PaymentMethodEndpoints
{
    public static void MapPaymentMethods(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/payment-methods")
            .WithTags("Tarjetas y cuentas")
            .RequireAuthorization()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapGet("", ListAsync).WithSummary("Listar las tarjetas y cuentas");
        group.MapPost("", CreateAsync).WithSummary("Crear una tarjeta o cuenta")
            .WithDescription("Solo se aceptan las cuatro últimas cifras, nunca el número completo.");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Editar una tarjeta o cuenta");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar una tarjeta o cuenta")
            .WithDescription("Sus gastos se conservan y quedan sin asignar.");
        group.MapPost("/{id:long}/assign-pending", AssignPendingAsync)
            .WithSummary("Asignarle los gastos de la categoría Tarjeta que están sin asignar");
    }

    private static Task<List<PaymentMethodResponse>> ListAsync(PaymentMethodService service, CancellationToken token) =>
        service.ListAsync(token);

    private static async Task<Results<Ok<PaymentMethodResponse>, BadRequest, Conflict>> CreateAsync(
        PaymentMethodRequest request, PaymentMethodService service, CancellationToken token)
    {
        if (!request.IsValid()) return TypedResults.BadRequest();
        var method = await service.CreateAsync(request, token);
        return method is null ? TypedResults.Conflict() : TypedResults.Ok(method);
    }

    private static async Task<Results<NoContent, BadRequest, NotFound, Conflict>> UpdateAsync(
        long id, PaymentMethodRequest request, PaymentMethodService service, CancellationToken token)
    {
        if (!request.IsValid()) return TypedResults.BadRequest();
        return await service.UpdateAsync(id, request, token) switch
        {
            PaymentMethodChange.NotFound => TypedResults.NotFound(),
            PaymentMethodChange.DuplicateName => TypedResults.Conflict(),
            _ => TypedResults.NoContent()
        };
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(
        long id, PaymentMethodService service, CancellationToken token) =>
        await service.DeleteAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<Results<NoContent, NotFound>> AssignPendingAsync(
        long id, PaymentMethodService service, CancellationToken token) =>
        await service.AssignPendingAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();
}
