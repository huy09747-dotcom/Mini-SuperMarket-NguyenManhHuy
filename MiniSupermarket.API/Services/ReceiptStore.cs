using System.Text.Json;

namespace MiniSupermarket.API.Services;

public record SaleLine(int ProductId, string ProductName, decimal UnitPrice, int Quantity);
public record Receipt(string Cashier, decimal CashReceived, List<SaleLine> Items);

public sealed class ReceiptStore(StoreFiles files)
{
    private readonly string folder = Path.Combine(files.Root, "receipts");

    // Chỉ chấp nhận mã POS do máy chủ tạo. Hai lần tạo lại LocalDB có thể trùng OrderId.
    private string FileName(int id, string number) => Path.Combine(folder, $"{id}-{number}.json");

    public async Task WriteAsync(int id, string orderNumber, Receipt receipt, CancellationToken ct)
    {
        Directory.CreateDirectory(folder);
        await using var output = new FileStream(FileName(id, orderNumber), FileMode.CreateNew, FileAccess.Write, FileShare.None,
            4096, FileOptions.Asynchronous);
        await JsonSerializer.SerializeAsync(output, new StoredReceipt(orderNumber, receipt), cancellationToken: ct);
    }

    public async Task<Receipt?> ReadAsync(int id, string orderNumber, CancellationToken ct)
    {
        if (orderNumber.Length != 16 || !orderNumber.StartsWith("POS-", StringComparison.Ordinal)
            || !orderNumber.Skip(4).All(char.IsAsciiHexDigit) || !File.Exists(FileName(id, orderNumber))) return null;
        await using var input = File.OpenRead(FileName(id, orderNumber));
        var stored = await JsonSerializer.DeserializeAsync<StoredReceipt>(input, cancellationToken: ct);
        return stored?.OrderNumber == orderNumber ? stored.Receipt : null;
    }

    private record StoredReceipt(string OrderNumber, Receipt Receipt);
}
