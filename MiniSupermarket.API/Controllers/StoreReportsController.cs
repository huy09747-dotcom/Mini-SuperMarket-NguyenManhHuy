using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Warehouse")]
[Route("api")]
public class StoreReportsController(SupermarketDbContext db) : ControllerBase
{
    [HttpPost("brands"), Tags("Brands")]
    public Task<IActionResult> CreateBrand(Brand brand, CancellationToken ct)
    {
        brand.BrandId = 0;
        brand.BrandName = brand.BrandName.Trim();
        db.Brands.Add(brand);
        return SaveAsync(brand, ct);
    }

    [HttpPut("brands/{id:int}"), Tags("Brands")]
    public async Task<IActionResult> UpdateBrand(int id, Brand input, CancellationToken ct)
    {
        var brand = await db.Brands.FindAsync([id], ct);
        if (brand is null) return NotFound();
        brand.BrandName = input.BrandName.Trim();
        brand.Description = input.Description;
        return await SaveAsync(null, ct);
    }

    [Authorize(Roles = "Admin"), HttpDelete("brands/{id:int}"), Tags("Brands")]
    public async Task<IActionResult> DeleteBrand(int id, CancellationToken ct)
    {
        var removed = await db.Brands.Where(b => b.BrandId == id).ExecuteDeleteAsync(ct);
        return removed == 0 ? NotFound() : NoContent();
    }

    [Authorize(Roles = "Admin"), HttpPost("orders"), Tags("Orders")]
    public Task<IActionResult> CreateOrder(Order input, CancellationToken ct) => SaveOrder(null, input, ct);

    [Authorize(Roles = "Admin"), HttpPut("orders/{id:int}"), Tags("Orders")]
    public Task<IActionResult> UpdateOrder(int id, Order input, CancellationToken ct) => SaveOrder(id, input, ct);

    private async Task<IActionResult> SaveOrder(int? id, Order input, CancellationToken ct)
    {
        if (input.OrderDate == default || input.Discount < 0 || input.Discount > input.TotalAmount)
            return BadRequest(new { message = "Kiểm tra ngày lập và số tiền giảm giá." });
        input.OrderNumber = input.OrderNumber.Trim();
        if (input.OrderNumber.StartsWith("POS-", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Mã bắt đầu bằng POS- dành riêng cho giao dịch tại quầy." });
        if (id.HasValue)
        {
            var order = await db.Orders.FindAsync([id.Value], ct);
            if (order is null) return NotFound();
            if (order.OrderNumber.StartsWith("POS-", StringComparison.OrdinalIgnoreCase))
                return Conflict(new { message = "Không thể thay đổi hóa đơn đã thanh toán tại quầy." });
            input.OrderId = id.Value;
            db.Entry(order).CurrentValues.SetValues(input);
            return await SaveAsync(null, ct);
        }
        input.OrderId = 0;
        db.Orders.Add(input);
        return await SaveAsync(input, ct);
    }

    [Authorize(Roles = "Admin"), HttpDelete("orders/{id:int}"), Tags("Orders")]
    public async Task<IActionResult> DeleteOrder(int id, CancellationToken ct)
    {
        if (await db.Orders.AnyAsync(o => o.OrderId == id && o.OrderNumber.StartsWith("POS-"), ct))
            return Conflict(new { message = "Không thể xóa hóa đơn đã thanh toán tại quầy." });
        var removed = await db.Orders.Where(o => o.OrderId == id).ExecuteDeleteAsync(ct);
        return removed == 0 ? NotFound() : NoContent();
    }

    [HttpPost("productbatches"), Tags("ProductBatches")]
    public Task<IActionResult> CreateBatch(ProductBatch input, CancellationToken ct) => ChangeBatch(null, input, ct);

    [HttpPut("productbatches/{id:int}"), Tags("ProductBatches")]
    public Task<IActionResult> UpdateBatch(int id, ProductBatch input, CancellationToken ct) => ChangeBatch(id, input, ct);

    [Authorize(Roles = "Admin"), HttpDelete("productbatches/{id:int}"), Tags("ProductBatches")]
    public Task<IActionResult> DeleteBatch(int id, CancellationToken ct) => ChangeBatch(id, null, ct);

    private async Task<IActionResult> ChangeBatch(int? id, ProductBatch? input, CancellationToken ct)
    {
        if (input != null && (input.ManufactureDate == default || input.ExpiryDate <= input.ManufactureDate
            || input.ImportPrice < 0 || input.Quantity < 0))
            return BadRequest(new { message = "Kiểm tra ngày sản xuất, hạn sử dụng, giá nhập và số lượng." });

        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        if (!await db.TryLockStockAsync(ct))
            return Conflict(new { message = "Kho đang được cập nhật. Vui lòng thử lại sau." });
        var existing = id.HasValue ? await db.ProductBatches.FindAsync([id.Value], ct) : null;
        if (id.HasValue && existing is null) return NotFound();

        if (existing != null && input != null && !existing.RowVersion.SequenceEqual(input.RowVersion))
            return Conflict(new { message = "Lô hàng đã thay đổi. Hãy tải lại trước khi sửa để tránh ghi đè số lượng." });

        // Điều chỉnh tồn theo phần chênh lệch, kể cả khi chuyển lô sang sản phẩm khác.
        if (existing != null)
        {
            var previous = await db.Products.FindAsync([existing.ProductId], ct);
            if (previous == null || previous.StockQuantity < existing.Quantity)
                return Conflict(new { message = "Tồn kho hiện tại thấp hơn số lượng trong lô." });
            previous.StockQuantity -= existing.Quantity;
        }
        if (input == null)
        {
            db.ProductBatches.Remove(existing!);
        }
        else
        {
            var product = await db.Products.FindAsync([input.ProductId], ct);
            if (product == null || input.Quantity > int.MaxValue - product.StockQuantity)
                return BadRequest(new { message = "Sản phẩm hoặc số lượng không hợp lệ." });
            product.StockQuantity += input.Quantity;
            input.BatchCode = input.BatchCode.Trim();
            input.BatchId = id ?? 0;
            input.RowVersion = existing?.RowVersion ?? [];
            if (existing == null)
                db.ProductBatches.Add(input);
            else
                db.Entry(existing).CurrentValues.SetValues(input);
        }
        return await SaveAsync(id.HasValue ? null : input, ct);
    }

    private async Task<IActionResult> SaveAsync(object? created, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            if (db.Database.CurrentTransaction is { } transaction)
                await transaction.CommitAsync(ct);
            return created == null ? NoContent() : StatusCode(201, created);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Dữ liệu đã thay đổi. Vui lòng tải lại." });
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Tên thương hiệu, mã lô hoặc mã hóa đơn đã tồn tại." });
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return BadRequest(new { message = "Dữ liệu liên kết không hợp lệ. Hãy tải lại danh sách." });
        }
    }

    [HttpGet("brands")]
    [Tags("Brands")]
    public async Task<IActionResult> Brands(CancellationToken ct)
    {
        var rows = await db.Brands.AsNoTracking().OrderBy(b => b.BrandId)
            .Select(b => new
            {
                b.BrandId, b.BrandName, b.Description,
                ProductCount = db.Products.Count(p => p.BrandId == b.BrandId)
            }).ToListAsync(ct);
        return Ok(rows);
    }

    [HttpGet("productbatches")]
    [Tags("ProductBatches")]
    public async Task<IActionResult> ProductBatches(CancellationToken ct)
    {
        var rows = from batch in db.ProductBatches.AsNoTracking()
                   join product in db.Products on batch.ProductId equals product.ProductId
                   orderby batch.ExpiryDate, batch.BatchId
                   select new
                   {
                       batch.BatchId, batch.RowVersion, batch.BatchCode, batch.ProductId, product.ProductName,
                       batch.ManufactureDate, batch.ExpiryDate, batch.Quantity, batch.ImportPrice
                   };
        return Ok(await rows.ToListAsync(ct));
    }

    [Authorize(Roles = "Admin"), HttpGet("orders")]
    [Tags("Orders")]
    public async Task<IActionResult> Orders(CancellationToken ct)
    {
        var rows = from order in db.Orders.AsNoTracking()
                   join member in db.Customers on order.CustomerId equals member.CustomerId into members
                   from customer in members.DefaultIfEmpty()
                   orderby order.OrderDate descending, order.OrderId descending
                   select new
                   {
                       order.OrderId, order.OrderNumber, order.OrderDate, order.CustomerId,
                       CustomerName = customer == null ? "Khách lẻ" : customer.CustomerName,
                       order.TotalAmount, order.Discount, order.FinalAmount, order.PaymentMethod, order.Status
                   };
        return Ok(await rows.ToListAsync(ct));
    }
}
