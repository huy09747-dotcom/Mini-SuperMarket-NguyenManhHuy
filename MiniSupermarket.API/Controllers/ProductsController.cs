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
    public Task<IActionResult> Create(Product input, CancellationToken ct) => Save(null, input, ct);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, Product input, CancellationToken ct) => Save(id, input, ct);

    private async Task<IActionResult> Save(int? id, Product input, CancellationToken ct)
    {
        var barcode = Product.NormalizeBarcode(input.Barcode);
        if (barcode == null)
            return BadRequest(new { message = "Mã vạch chỉ gồm 1 đến 3 chữ số, ví dụ 016." });

        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var product = id.HasValue ? await db.Products.FindAsync([id.Value], ct) : new Product();
        if (product is null)
            return NotFound();

        if (input.Price < 0 || input.StockQuantity < 0)
            return BadRequest(new { message = "Giá và tồn kho phải từ 0 trở lên." });
        if (!await db.Categories.AnyAsync(c => c.CategoryId == input.CategoryId, ct))
            return BadRequest(new { message = "Nhóm hàng không tồn tại." });
        if (await db.Products.AnyAsync(p => p.Barcode == barcode && p.ProductId != product.ProductId, ct))
            return Conflict(new { message = "Mã vạch đã được sử dụng." });
        if (id.HasValue && input.StockQuantity < await db.ProductBatches
            .Where(b => b.ProductId == id).SumAsync(b => (long)b.Quantity, ct))
            return BadRequest(new { message = "Tồn kho phải đủ cho các lô hiện có. Hãy sửa số lượng tại Lô hàng." });

        if (!id.HasValue)
            db.Products.Add(product);
        product.Barcode = barcode;
        product.ProductName = input.ProductName.Trim();
        product.Price = input.Price;
        product.StockQuantity = input.StockQuantity;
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

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var removed = await db.Products.Where(p => p.ProductId == id).ExecuteDeleteAsync(ct);
        return removed == 0 ? NotFound() : NoContent();
    }
}
