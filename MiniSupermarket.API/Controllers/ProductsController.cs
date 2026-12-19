using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Warehouse")]
public class ProductsController(SupermarketDbContext db) : ControllerBase
{
    public record ProductInput(
        [Required] string Barcode, [Required, StringLength(150)] string ProductName,
        int CategoryId, int? BrandId, decimal? Price, int? StockQuantity);

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var products = await db.Products.AsNoTracking()
            .OrderBy(p => p.CategoryId).ThenBy(p => p.ProductId)
            .Select(p => new
            {
                p.ProductId, p.Barcode, p.ProductName, p.Price, p.StockQuantity,
                p.CategoryId, p.Category!.CategoryName, p.BrandId,
                BrandName = db.Brands.Where(b => b.BrandId == p.BrandId).Select(b => b.BrandName).FirstOrDefault()
            }).ToListAsync(ct);
        return Ok(products);
    }

    [HttpPost]
    public Task<IActionResult> Create(ProductInput input, CancellationToken ct) => Save(null, input, ct);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, ProductInput input, CancellationToken ct) => Save(id, input, ct);

    private async Task<IActionResult> Save(int? id, ProductInput input, CancellationToken ct)
    {
        var barcode = Product.NormalizeBarcode(input.Barcode);
        if (barcode == null)
            return BadRequest(new { message = "Mã vạch chỉ gồm 1 đến 3 chữ số, ví dụ 016." });

        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        if (!await db.TryLockStockAsync(ct))
            return Conflict(new { message = "Kho đang được cập nhật. Vui lòng thử lại sau." });
        var product = id.HasValue ? await db.Products.FindAsync([id.Value], ct) : new Product();
        if (product is null)
            return NotFound();

        // Không ghi đè tồn từ màn hình sửa sản phẩm, kể cả với Admin.
        if (input.StockQuantity.HasValue && input.StockQuantity != product.StockQuantity)
            return BadRequest(new { message = "Tồn kho chỉ thay đổi khi cập nhật lô hàng hoặc bán hàng. Hãy tải lại." });
        if (!User.IsInRole("Admin") && input.Price.HasValue && input.Price != product.Price)
            return Forbid();
        if (User.IsInRole("Admin") && input.Price is <= 0 or > 9999999999999999.99m)
            return BadRequest(new { message = "Giá bán phải lớn hơn 0 và nằm trong phạm vi cho phép." });
        if (!await db.Categories.AnyAsync(c => c.CategoryId == input.CategoryId, ct))
            return BadRequest(new { message = "Nhóm hàng không tồn tại." });
        if (await db.Products.AnyAsync(p => p.Barcode == barcode && p.ProductId != product.ProductId, ct))
            return Conflict(new { message = "Mã vạch đã được sử dụng." });

        if (!id.HasValue)
            db.Products.Add(product);
        product.Barcode = barcode;
        product.ProductName = input.ProductName.Trim();
        if (User.IsInRole("Admin") && input.Price is decimal price) product.Price = price;
        product.CategoryId = input.CategoryId;
        product.BrandId = input.BrandId;
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return id.HasValue ? NoContent() : StatusCode(201, product);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
        {
            return Conflict(new { message = "Nhóm hàng hoặc thương hiệu không tồn tại." });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var removed = await db.Products.Where(p => p.ProductId == id).ExecuteDeleteAsync(ct);
        return removed == 0 ? NotFound() : NoContent();
    }
}
