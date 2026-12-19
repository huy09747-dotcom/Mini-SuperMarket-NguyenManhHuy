using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Services;

public record SaleLine(int ProductId, string ProductName, decimal UnitPrice, int Quantity);
public record Receipt(string Cashier, decimal CashReceived, List<SaleLine> Items);

public static class ReceiptStore
{
    private record StoredReceipt(string OrderNumber, Receipt Receipt);

    // Chạy riêng một lần khi nâng cấp máy từng lưu hóa đơn trong thư mục receipts.
    public static async Task<int> ImportLegacyAsync(SupermarketDbContext db, StoreFiles files)
    {
        var folder = Path.Combine(files.Root, "receipts");
        var orders = await db.Orders.Where(o => o.ReceiptJson == null && o.OrderNumber.StartsWith("POS-")).ToListAsync();
        foreach (var order in orders)
        {
            var number = order.OrderNumber;
            if (number.Length != 16 || !number.StartsWith("POS-", StringComparison.Ordinal)
                || !number.Skip(4).All(char.IsAsciiHexDigit)) continue;
            var path = Path.Combine(folder, $"{order.OrderId}-{number}.json");
            if (!File.Exists(path)) continue;
            await using var input = File.OpenRead(path);
            var stored = await JsonSerializer.DeserializeAsync<StoredReceipt>(input);
            if (stored?.OrderNumber != number || stored.Receipt?.Items is not { Count: > 0 } items ||
                items.Any(i => i.Quantity <= 0 || i.UnitPrice < 0) ||
                items.Sum(i => i.UnitPrice * i.Quantity) != order.TotalAmount)
                throw new InvalidDataException($"Chi tiết không khớp hóa đơn {number}.");
            order.ReceiptJson = JsonSerializer.Serialize(stored.Receipt);
        }
        return await db.SaveChangesAsync();
    }
}
