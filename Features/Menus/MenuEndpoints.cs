using GestorPersonal.Features.Validation;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Menus;

public static class MenuEndpoints
{
    public static void MapMenus(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/menus")
            .WithTags("Menús propios")
            .RequireAuthorization()
            .ValidateRequests()
            .WithMetadata(new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)));

        group.MapGet("", ListAsync).WithSummary("Listar los menús creados por el usuario");
        group.MapPost("", CreateAsync).WithSummary("Crear un menú de gastos o de ingresos");
        group.MapPut("/{id:long}", UpdateAsync).WithSummary("Cambiar el nombre o el icono de un menú")
            .WithDescription("Sus movimientos pasan a la categoría con el nombre nuevo. El área no cambia.");
        group.MapDelete("/{id:long}", DeleteAsync).WithSummary("Eliminar un menú")
            .WithDescription("Sus movimientos no se borran.");
    }

    private static Task<List<MenuResponse>> ListAsync(MenuService service, CancellationToken token) =>
        service.ListAsync(token);

    private static async Task<Results<Ok<MenuResponse>, Conflict>> CreateAsync(
        MenuRequest request, MenuService service, CancellationToken token)
    {
        var menu = await service.CreateAsync(request, token);
        return menu is null ? TypedResults.Conflict() : TypedResults.Ok(menu);
    }

    private static async Task<Results<NoContent, NotFound, Conflict>> UpdateAsync(
        long id, MenuRequest request, MenuService service, CancellationToken token)
    {
        return await service.UpdateAsync(id, request, token) switch
        {
            MenuChange.NotFound => TypedResults.NotFound(),
            MenuChange.DuplicateName => TypedResults.Conflict(),
            _ => TypedResults.NoContent()
        };
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(long id, MenuService service, CancellationToken token) =>
        await service.DeleteAsync(id, token) ? TypedResults.NoContent() : TypedResults.NotFound();
}
