using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        return Ok(await db.Customers.AsNoTracking().OrderBy(x => x.CustomerId).ToListAsync(ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var customer = await db.Customers.AsNoTracking().SingleOrDefaultAsync(x => x.CustomerId == id, ct);
        return customer is null ? NotFound(new { message = "Không tìm thấy khách hàng." }) : Ok(customer);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm." });

        keyword = keyword.Trim();
        var matches = await db.Customers.AsNoTracking()
            .Where(x => x.CustomerName.Contains(keyword) || x.PhoneNumber.Contains(keyword))
            .OrderBy(x => x.CustomerId).ToListAsync(ct);
        return Ok(matches);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Customer customer, CancellationToken ct)
    {
        customer.CustomerId = 0;
        customer.CustomerName = customer.CustomerName.Trim();
        db.Customers.Add(customer);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
        }
        return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Customer input, CancellationToken ct)
    {
        var customer = await db.Customers.FindAsync([id], ct);
        if (customer is null)
            return NotFound(new { message = "Không tìm thấy khách hàng." });

        customer.CustomerName = input.CustomerName.Trim();
        customer.PhoneNumber = input.PhoneNumber;
        customer.Address = input.Address;
        customer.RewardPoints = input.RewardPoints;
        customer.MembershipRank = input.MembershipRank;
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var removed = await db.Customers.Where(x => x.CustomerId == id).ExecuteDeleteAsync(ct);
        return removed == 0 ? NotFound() : NoContent();
    }
}
