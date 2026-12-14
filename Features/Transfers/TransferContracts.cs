using GestorPersonal.Features.Validation;

namespace GestorPersonal.Features.Transfers;

/// <param name="FromAccountId">Cuenta de la que sale. Null si es una del usuario que no está en la aplicación.</param>
/// <param name="ToAccountId">Cuenta a la que llega. Null si es una del usuario que no está en la aplicación.</param>
public sealed record TransferRequest(DateOnly Date, long Cents, long? FromAccountId, long? ToAccountId, string? Description = null) : IValidated
{
    public string? CleanDescription => string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();

    /// <summary>Cuentas de la aplicación que intervienen: una o dos.</summary>
    public long[] Accounts => [.. new[] { FromAccountId, ToAccountId }.OfType<long>()];

    // Si las dos son null también son iguales.
    public void Validate(RequestErrors errors)
    {
        errors.Movement(Date, Cents, CleanDescription);
        errors.Require(FromAccountId != ToAccountId, "toAccountId", "Elige dos cuentas distintas.");
    }
}

public sealed record TransferCreated(long Id);
