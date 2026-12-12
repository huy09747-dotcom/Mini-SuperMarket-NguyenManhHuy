using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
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
                p.CategoryId, p.Category!.CategoryName
            }).ToListAsync(ct);
        return Ok(products);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Product input, CancellationToken ct)
    {
        var product = await db.Products.FindAsync([id], ct);
        if (product is null)
            return NotFound();

        if (input.Price < 0 || input.StockQuantity < 0)
            return BadRequest(new { message = "Giá và tồn kho phải từ 0 trở lên." });
        if (!await db.Categories.AnyAsync(c => c.CategoryId == input.CategoryId, ct))
            return BadRequest(new { message = "Nhóm hàng không tồn tại." });

        product.Barcode = input.Barcode.Trim();
        product.ProductName = input.ProductName.Trim();
        product.Price = input.Price;
        product.StockQuantity = input.StockQuantity;
        product.CategoryId = input.CategoryId;
        try
        {
            await db.SaveChangesAsync(ct);
            return NoContent();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
        {
            return Conflict(new { message = "Nhóm hàng vừa bị xóa." });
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
