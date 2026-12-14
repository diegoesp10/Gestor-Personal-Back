using GestorPersonal.Features.Accounts;
using GestorPersonal.Features.Search;
using GestorPersonal.Features.Validation;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Incomes;

public static class IncomeEndpoints
{
    public static void MapIncomes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/incomes")
            .WithTags("Ingresos")
            .RequireAuthorization()
            .ValidateRequests()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapGet("", ListAsync).WithSummary("Listar los ingresos");
        group.MapGet("/search", SearchAsync).WithSummary("Buscar ingresos por páginas")
            .WithDescription("`q` admite palabras, importes y hashtags de tipo: `partido #fútbol`.");
        group.MapPost("", CreateAsync).WithSummary("Crear un ingreso");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Editar un ingreso");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar un ingreso definitivamente");
    }

    private static Task<List<IncomeResponse>> ListAsync(IncomeService service, CancellationToken token) =>
        service.ListAsync(token);

    private static async Task<Ok<SearchPage<IncomeResponse>>> SearchAsync(
        [AsParameters] IncomeSearch search, IncomeService service, CancellationToken token) =>
        TypedResults.Ok(await service.SearchAsync(search, token));

    private static async Task<Results<Ok<IncomeCreated>, ValidationProblem>> CreateAsync(
        IncomeRequest request, IncomeService service, AccountService accounts, CancellationToken token) =>
        await accounts.ExistsAsync(request.AccountId, token) ? TypedResults.Ok(new IncomeCreated(await service.CreateAsync(request, token))) : UnknownAccount;

    private static async Task<Results<NoContent, ValidationProblem, NotFound>> UpdateAsync(
        long id, IncomeRequest request, IncomeService service, AccountService accounts, CancellationToken token)
    {
        if (!await accounts.ExistsAsync(request.AccountId, token)) return UnknownAccount;
        return await service.UpdateAsync(id, request, token) ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(
        long id, IncomeService service, CancellationToken token) =>
        await service.DeleteAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();

    private static ValidationProblem UnknownAccount => RequestErrors.Of("accountId", "Elige una de tus cuentas.");
}
