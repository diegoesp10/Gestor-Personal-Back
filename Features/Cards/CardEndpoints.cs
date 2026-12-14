using GestorPersonal.Features.Validation;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Cards;

public static class CardEndpoints
{
    public static void MapCards(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cards")
            .WithTags("Tarjetas")
            .RequireAuthorization()
            .ValidateRequests()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapPost("", CreateAsync).WithSummary("Añadir una tarjeta a una cuenta")
            .WithDescription("Las tarjetas se listan con su cuenta en `/api/accounts`. Solo se aceptan las cuatro últimas cifras.");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Editar una tarjeta")
            .WithDescription("Si pasa a otra cuenta, sus gastos van con ella.");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar una tarjeta")
            .WithDescription("Sus gastos se conservan en la cuenta.");
    }

    private static async Task<Results<Ok<CardResponse>, ValidationProblem, Conflict>> CreateAsync(
        CardRequest request, CardService service, CancellationToken token)
    {
        return await service.CreateAsync(request, token) switch
        {
            (CardChange.Done, { } card) => TypedResults.Ok(card),
            (CardChange.DuplicateName, _) => TypedResults.Conflict(),
            _ => RequestErrors.Of("accountId", "Elige una de tus cuentas.")
        };
    }

    private static async Task<Results<NoContent, ValidationProblem, NotFound, Conflict>> UpdateAsync(
        long id, CardRequest request, CardService service, CancellationToken token)
    {
        return await service.UpdateAsync(id, request, token) switch
        {
            CardChange.Done => TypedResults.NoContent(),
            CardChange.NotFound => TypedResults.NotFound(),
            CardChange.DuplicateName => TypedResults.Conflict(),
            _ => RequestErrors.Of("accountId", "Elige una de tus cuentas.")
        };
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(long id, CardService service, CancellationToken token) =>
        await service.DeleteAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();
}
