using System.Security.Claims;

namespace GestorPersonal.Features.Auth;

/// <summary>Usuario de la sesión. Todo acceso a datos personales debe filtrarse por su Id.</summary>
public sealed class CurrentUser(IHttpContextAccessor accessor)
{
    public Guid Id => Guid.Parse(
        accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("No hay un usuario con la sesión iniciada."));
}
