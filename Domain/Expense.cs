namespace GestorPersonal.Domain;

public sealed class Expense
{
    public long Id { get; init; }
    public required long UserId { get; init; }
    public DateOnly Date { get; set; }
    public required string Title { get; set; }
    public required string Category { get; set; }
    public long Cents { get; set; }
    public bool Included { get; set; }
    public required string Origin { get; init; }
    public long? AccountId { get; init; }
    public string? ExternalId { get; init; }
}
