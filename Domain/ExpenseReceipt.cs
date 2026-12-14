namespace GestorPersonal.Domain;

public sealed class ExpenseReceipt
{
    public long Id { get; init; }
    public long ExpenseId { get; init; }
    public required string Name { get; init; }
    public string? Url { get; init; }
    public string? ContentType { get; init; }
    public byte[]? Content { get; init; }
    public int Size { get; init; }
}
