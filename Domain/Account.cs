namespace GestorPersonal.Domain;

public sealed class Account
{
    public long Id { get; init; }
    public required long UserId { get; init; }
    public required string Provider { get; init; }
    public required string ExternalId { get; init; }
    public required string Name { get; set; }
}
