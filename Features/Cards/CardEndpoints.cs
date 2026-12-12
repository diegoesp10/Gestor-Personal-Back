using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Cards;

public static class CardEndpoints
{
    public static void MapCards(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cards")
            .WithTags("Tarjetas")
            .RequireAuthorization()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapGet("", ListAsync).WithSummary("Listar las tarjetas");
        group.MapPost("", CreateAsync).WithSummary("Crear una tarjeta")
            .WithDescription("Solo se aceptan las cuatro últimas cifras, nunca el número completo.");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Editar una tarjeta");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar una tarjeta")
            .WithDescription("Sus gastos se conservan y quedan sin tarjeta asignada.");
        group.MapPost("/{id:long}/assign-pending", AssignPendingAsync)
            .WithSummary("Asignar a la tarjeta los gastos que no tienen ninguna");
    }

    private static Task<List<CardResponse>> ListAsync(CardService service, CancellationToken token) =>
        service.ListAsync(token);

    private static async Task<Results<Ok<CardResponse>, BadRequest, Conflict>> CreateAsync(
        CardRequest request, CardService service, CancellationToken token)
    {
        if (!request.IsValid()) return TypedResults.BadRequest();
        var card = await service.CreateAsync(request, token);
        return card is null ? TypedResults.Conflict() : TypedResults.Ok(card);
    }

    private static async Task<Results<NoContent, BadRequest, NotFound, Conflict>> UpdateAsync(
        long id, CardRequest request, CardService service, CancellationToken token)
    {
        if (!request.IsValid()) return TypedResults.BadRequest();
        return await service.UpdateAsync(id, request, token) switch
        {
            CardChange.NotFound => TypedResults.NotFound(),
            CardChange.DuplicateName => TypedResults.Conflict(),
            _ => TypedResults.NoContent()
        };
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(
        long id, CardService service, CancellationToken token) =>
        await service.DeleteAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static async Task<Results<NoContent, NotFound>> AssignPendingAsync(
        long id, CardService service, CancellationToken token) =>
        await service.AssignPendingAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();
}
