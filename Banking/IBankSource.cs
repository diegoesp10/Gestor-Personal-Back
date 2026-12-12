namespace GestorPersonal.Banking;

// El adaptador de cada entidad devolverá identificadores estables para conciliar operaciones.
public interface IBankSource
{
    IAsyncEnumerable<BankEntry> ReadAsync(string accountId, DateOnly since, CancellationToken token);
}

public sealed record BankEntry(string ExternalId, DateOnly Date, string Description, long SignedCents, string Currency);
