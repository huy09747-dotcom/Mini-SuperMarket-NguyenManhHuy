using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard() => Ok(new { message = "Chào mừng quản trị viên." });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos() => Ok(new { message = "Màn hình thu ngân đã sẵn sàng." });

    [HttpGet]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        return Ok(await db.Categories.AsNoTracking().OrderBy(x => x.CategoryId).ToListAsync(ct));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var category = await db.Categories.AsNoTracking().SingleOrDefaultAsync(x => x.CategoryId == id, ct);
        return category is null ? NotFound(new { message = "Không tìm thấy nhóm hàng." }) : Ok(category);
    }

    [HttpGet("search")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Search([FromQuery] string? keyword, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm." });

        keyword = keyword.Trim();
        var matches = await db.Categories.AsNoTracking()
            .Where(x => x.CategoryName.Contains(keyword))
            .OrderBy(x => x.CategoryId).ToListAsync(ct);
        return Ok(matches);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Create(Category category, CancellationToken ct)
    {
        category.CategoryId = 0;
        category.CategoryName = category.CategoryName.Trim();
        db.Categories.Add(category);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, Category input, CancellationToken ct)
    {
        var category = await db.Categories.FindAsync([id], ct);
        if (category is null)
            return NotFound(new { message = "Không tìm thấy nhóm hàng." });

        category.CategoryName = input.CategoryName.Trim();
        category.Description = input.Description;
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            var removed = await db.Categories.Where(x => x.CategoryId == id).ExecuteDeleteAsync(ct);
            return removed == 0 ? NotFound() : NoContent();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return Conflict(new { message = "Nhóm hàng đang có sản phẩm." });
        }
    }
}
