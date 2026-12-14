using GestorPersonal.Features.Validation;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Accounts;

public static class AccountEndpoints
{
    public static void MapAccounts(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/accounts")
            .WithTags("Cuentas")
            .RequireAuthorization()
            .ValidateRequests()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapGet("", ListAsync).WithSummary("Listar las cuentas con sus tarjetas y su saldo");
        group.MapGet("/{id:long}/movements", MovementsAsync).WithSummary("Buscar los movimientos de una cuenta por páginas")
            .WithDescription("Ingresos, gastos y transferencias juntos, también lo pagado con sus tarjetas. `q` admite palabras, importes y hashtags de tipo.");
        group.MapPost("", CreateAsync).WithSummary("Crear una cuenta")
            .WithDescription("`Bank` es dinero en un banco, `Cash` en efectivo y `Wallet` un monedero sin saldo. Solo se aceptan las cuatro últimas cifras.");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Editar una cuenta");
        group.MapPut("/{id:long}/balance", SetBalanceAsync).WithSummary("Indicar cuánto dinero hay ahora en una cuenta")
            .WithDescription("Los movimientos que se apunten después suman o restan. Los monederos no llevan saldo y devuelven 409.");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar una cuenta")
            .WithDescription("Si tiene movimientos o tarjetas, `moveTo` indica la cuenta a la que pasan. Sin él devuelve 409.");
    }

    private static Task<List<AccountResponse>> ListAsync(AccountService service, CancellationToken token) => service.ListAsync(token);

    private static async Task<Results<Ok<MovementPage>, NotFound>> MovementsAsync(
        long id, [AsParameters] MovementSearch search, AccountService service, AccountMovements movements, CancellationToken token)
    {
        if (!await service.ExistsAsync(id, token)) return TypedResults.NotFound();
        return TypedResults.Ok(await movements.SearchAsync(id, search, token));
    }

    private static async Task<Results<Ok<AccountCreated>, Conflict>> CreateAsync(
        AccountRequest request, AccountService service, CancellationToken token) =>
        await service.CreateAsync(request, token) is { } id ? TypedResults.Ok(new AccountCreated(id)) : TypedResults.Conflict();

    private static async Task<Results<NoContent, NotFound, Conflict>> UpdateAsync(
        long id, AccountRequest request, AccountService service, CancellationToken token) =>
        ToResult(await service.UpdateAsync(id, request, token));

    private static async Task<Results<NoContent, NotFound, Conflict>> SetBalanceAsync(
        long id, BalanceRequest request, AccountService service, CancellationToken token) =>
        ToResult(await service.SetBalanceAsync(id, request.Cents, token));

    private static async Task<Results<NoContent, NotFound, Conflict>> DeleteAsync(
        long id, long? moveTo, AccountService service, CancellationToken token) =>
        ToResult(await service.DeleteAsync(id, moveTo, token));

    private static Results<NoContent, NotFound, Conflict> ToResult(AccountChange change) => change switch
    {
        AccountChange.Done => TypedResults.NoContent(),
        AccountChange.NotFound => TypedResults.NotFound(),
        _ => TypedResults.Conflict()
    };
}
