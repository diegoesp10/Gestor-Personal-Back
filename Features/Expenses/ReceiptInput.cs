using System.Text.Json;
using GestorPersonal.Domain;
using GestorPersonal.Features.Validation;

namespace GestorPersonal.Features.Expenses;

public sealed record ReceiptInfo(long Id, string Name, string? Url, string? ContentType, int Size);
public sealed record ReceiptDraft(string Name, string? Url, string? ContentType, byte[]? Bytes)
{
    public ExpenseReceipt Create(long expenseId = 0) => new()
    {
        ExpenseId = expenseId, Name = Name, Url = Url, ContentType = ContentType,
        Content = Bytes, Size = Bytes?.Length ?? 0
    };
}

public sealed record ReceiptInput(ExpenseRequest Expense, List<ReceiptDraft> Add, long[] Remove)
{
    public const int Limit = 5;
    public const int FileLimit = 8 * 1024 * 1024;
    public const int TotalLimit = 20 * 1024 * 1024;
    public const int RequestLimit = TotalLimit + 128 * 1024;

    private sealed record Payload(ExpenseRequest? Expense, string[]? Links, long[]? Remove);

    public static async Task<ReceiptInput> ReadAsync(HttpRequest request, CancellationToken token)
    {
        if (request.GetTypedHeaders().ContentType?.MediaType.Value != "multipart/form-data")
            throw new InvalidDataException();
        var form = await request.ReadFormAsync(token);
        if (form["payload"].Count != 1 || form["payload"][0] is not { Length: > 0 and <= 65536 } json)
            throw new InvalidDataException();
        var data = JsonSerializer.Deserialize<Payload>(json, ValidationExtensions.StrictJson);
        if (data?.Expense is null || data.Links is null || data.Remove is null ||
            data.Links.Length + form.Files.Count > Limit || data.Remove.Length > Limit ||
            data.Remove.Any(id => id <= 0) || data.Remove.Distinct().Count() != data.Remove.Length ||
            form.Files.Sum(file => file.Length) > TotalLimit) throw new InvalidDataException();

        List<ReceiptDraft> add = [];
        foreach (var link in data.Links)
        {
            if (!TryLink(link, out var url)) throw new InvalidDataException();
            add.Add(new(url.IdnHost, url.AbsoluteUri, null, null));
        }
        foreach (var file in form.Files)
        {
            var name = Path.GetFileName(file.FileName.Replace('\\', '/')).Trim();
            if (file.Name != "files" || name.Length is 0 or > 180 || name.Any(char.IsControl)
                || file.Length is <= 0 or > FileLimit) throw new InvalidDataException();
            var bytes = new byte[(int)file.Length];
            await using var stream = file.OpenReadStream();
            await stream.ReadExactlyAsync(bytes, token);
            var mime = DetectType(name, bytes) ?? throw new InvalidDataException();
            add.Add(new(name, null, mime, bytes));
        }
        return new(data.Expense, add, data.Remove);
    }

    // Los enlaces se abren en el navegador. El servidor nunca solicita la URL.
    public static bool TryLink(string? value, out Uri url)
    {
        url = null!;
        if (string.IsNullOrWhiteSpace(value) || value.Length > 2048 || value.Any(char.IsControl)
            || value.Contains('\\') || !Uri.TryCreate(value, UriKind.Absolute, out var parsed)
            || parsed.Scheme is not ("http" or "https") || parsed.UserInfo.Length != 0
            || parsed.HostNameType is not (UriHostNameType.Dns or UriHostNameType.IPv4 or UriHostNameType.IPv6)
            || parsed.IdnHost.Length is 0 or > 180 || parsed.AbsoluteUri.Length > 2048) return false;
        url = parsed;
        return true;
    }

    public static string? DetectType(string name, ReadOnlySpan<byte> b) =>
        Path.GetExtension(name).ToLowerInvariant() switch
        {
            ".pdf" when b.StartsWith("%PDF-"u8) && b[Math.Max(0, b.Length - 1024)..].IndexOf("%%EOF"u8) >= 0 => "application/pdf",
            ".png" when b.Length >= 33 && b[0] == 137 && b[1..].StartsWith("PNG\r\n\x1a\n"u8)
                && b[12..].StartsWith("IHDR"u8) => "image/png",
            ".jpg" or ".jpeg" when b.Length > 4 && b[0] == 255 && b[1] == 216 && b[2] == 255
                && b[^2] == 255 && b[^1] == 217 => "image/jpeg",
            ".webp" when b.Length >= 20 && b.StartsWith("RIFF"u8) && b[8..].StartsWith("WEBPVP8"u8) => "image/webp",
            _ => null
        };
}
