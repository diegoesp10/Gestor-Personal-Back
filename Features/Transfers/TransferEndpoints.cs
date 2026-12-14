using GestorPersonal.Features.Validation;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Transfers;

public static class TransferEndpoints
{
    public static void MapTransfers(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/transfers")
            .WithTags("Transferencias")
            .RequireAuthorization()
            .ValidateRequests()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapPost("", CreateAsync).WithSummary("Crear una transferencia entre cuentas propias")
            .WithDescription("Cambia los saldos sin contar como ingreso ni gasto. Una de las dos cuentas puede ser null: es del usuario, pero no está en la aplicación.");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Editar una transferencia");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar una transferencia definitivamente");
    }

    private static async Task<Results<Ok<TransferCreated>, ValidationProblem>> CreateAsync(
        TransferRequest request, TransferService service, CancellationToken token) =>
        await service.CanUseAsync(request.Accounts, token) ? TypedResults.Ok(new TransferCreated(await service.CreateAsync(request, token))) : UnknownAccount;

    private static async Task<Results<NoContent, ValidationProblem, NotFound>> UpdateAsync(
        long id, TransferRequest request, TransferService service, CancellationToken token)
    {
        if (!await service.CanUseAsync(request.Accounts, token)) return UnknownAccount;
        return await service.UpdateAsync(id, request, token) ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(long id, TransferService service, CancellationToken token) =>
        await service.DeleteAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static ValidationProblem UnknownAccount => RequestErrors.Of("accountId", "Elige cuentas tuyas que lleven saldo.");
}
