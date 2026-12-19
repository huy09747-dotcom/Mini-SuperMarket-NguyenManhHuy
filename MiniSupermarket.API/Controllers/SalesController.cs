using System.Text.Json;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api"), Authorize(Roles = "Admin,Cashier"), Tags("POS")]
public class SalesController(SupermarketDbContext db) : ControllerBase
{
    public record CartLine([Range(1, int.MaxValue)] int ProductId, [Range(1, 100000)] int Quantity,
        [Required] decimal? UnitPrice);
    public record CheckoutRequest(string? CustomerPhone, [Required] decimal? CashReceived,
        [Required, MinLength(1), MaxLength(500)] List<CartLine> Items);

    [HttpGet("products/barcode/{barcode}")]
    public async Task<IActionResult> Barcode(string barcode, CancellationToken ct)
    {
        var code = Product.NormalizeBarcode(barcode);
        if (code == null)
            return BadRequest(new { message = "Nhập từ 1 đến 3 chữ số, ví dụ 001." });

        var today = DateOnly.FromDateTime(DateTime.Today);
        var product = await db.Products.AsNoTracking().Where(p => p.Barcode == code)
            .Select(p => new
            {
                p.ProductId, p.Barcode, p.ProductName, p.Price,
                StockQuantity = db.ProductBatches.Where(b => b.ProductId == p.ProductId &&
                    b.ManufactureDate <= today && today <= b.ExpiryDate).Sum(b => b.Quantity)
            }).FirstOrDefaultAsync(ct);
        if (product is { Price: <= 0 })
            return Conflict(new { message = "Sản phẩm chưa được Admin đặt giá bán." });
        return product == null ? NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này." }) : Ok(product);
    }

    [HttpPost("orders/checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest input, CancellationToken ct)
    {
        if (input.Items.Any(i => i is null) || input.Items.DistinctBy(i => i.ProductId).Count() != input.Items.Count)
            return BadRequest(new { message = "Mỗi sản phẩm phải có đúng một dòng trong giỏ hàng." });

        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        if (!await db.TryLockStockAsync(ct))
            return Conflict(new { message = "Kho đang được cập nhật. Vui lòng thử lại sau." });
        Customer? customer = null;
        if (!string.IsNullOrWhiteSpace(input.CustomerPhone))
        {
            customer = await db.Customers.SingleOrDefaultAsync(c => c.PhoneNumber == input.CustomerPhone.Trim(), ct);
            if (customer == null)
                return BadRequest(new { message = "Không tìm thấy thành viên. Để trống số điện thoại nếu là khách lẻ." });
        }

        var ids = input.Items.Select(i => i.ProductId).ToArray();
        var products = await db.Products.Where(p => ids.Contains(p.ProductId)).ToDictionaryAsync(p => p.ProductId, ct);
        var batches = await db.ProductBatches.Where(b => ids.Contains(b.ProductId) && b.Quantity > 0)
            .OrderBy(b => b.ExpiryDate).ThenBy(b => b.BatchId).ToListAsync(ct);
        var lines = new List<SaleLine>();
        decimal total = 0;
        foreach (var item in input.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product) || product.Price != item.UnitPrice)
                return Conflict(new { message = "Sản phẩm hoặc giá đã thay đổi. Hãy quét lại mã vạch." });

            if (product.Price <= 0)
                return Conflict(new { message = "Sản phẩm chưa được Admin đặt giá bán." });
            var lots = batches.Where(b => b.ProductId == item.ProductId).ToList();
            var valid = lots.Where(b => b.ManufactureDate <= today && today <= b.ExpiryDate).ToList();
            if (lots.Sum(b => (long)b.Quantity) != product.StockQuantity)
                return Conflict(new { message = $"Cần đối chiếu tồn kho với lô hàng của {product.ProductName}." });
            if (item.Quantity > valid.Sum(b => b.Quantity))
                return Conflict(new { message = $"Không đủ hàng còn hạn cho {product.ProductName}." });

            var remaining = item.Quantity;
            foreach (var batch in valid)
            {
                var sold = Math.Min(remaining, batch.Quantity);
                batch.Quantity -= sold;
                remaining -= sold;
                if (remaining == 0) break;
            }
            product.StockQuantity -= item.Quantity;
            total += item.Quantity * product.Price;
            lines.Add(new SaleLine(product.ProductId, product.ProductName, product.Price, item.Quantity));
        }

        if (total > 9999999999999999.99m || input.CashReceived is not decimal cash || cash < total)
            return BadRequest(new { message = "Kiểm tra tổng tiền và tiền khách đưa." });

        int points = 0;
        if (customer != null)
        {
            points = (int)Math.Min(1000000 - customer.RewardPoints, decimal.Floor(total / 10000m));
            customer.RewardPoints += points;
        }

        var order = new Order
        {
            OrderNumber = "POS-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(), OrderDate = now, CustomerId = customer?.CustomerId,
            ReceiptJson = JsonSerializer.Serialize(new Receipt(User.Identity!.Name!, cash, lines)),
            TotalAmount = total, PaymentMethod = "Tiền mặt", Status = "Đã thanh toán"
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return Ok(new { order.OrderId, order.OrderNumber, order.FinalAmount, Change = cash - total, Points = points });
    }
}
