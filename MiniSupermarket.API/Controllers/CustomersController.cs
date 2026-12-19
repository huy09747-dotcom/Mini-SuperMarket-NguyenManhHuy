using System.ComponentModel.DataAnnotations;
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
    public record CustomerInput(
        [Required, StringLength(100, MinimumLength = 2)] string CustomerName,
        [Required, RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")] string PhoneNumber,
        [StringLength(200)] string? Address,
        [Range(0, 1000000)] int? RewardPoints, [StringLength(50)] string? MembershipRank);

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
    public Task<IActionResult> Create(CustomerInput input, CancellationToken ct) => Save(null, input, ct);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, CustomerInput input, CancellationToken ct) => Save(id, input, ct);

    private async Task<IActionResult> Save(int? id, CustomerInput input, CancellationToken ct)
    {
        var customer = id.HasValue ? await db.Customers.FindAsync([id.Value], ct) : new Customer();
        if (customer == null)
            return NotFound(new { message = "Không tìm thấy khách hàng." });

        if (User.IsInRole("Admin"))
        {
            if (input.RewardPoints.HasValue) customer.RewardPoints = input.RewardPoints.Value;
            if (input.MembershipRank != null) customer.MembershipRank = input.MembershipRank;
        }
        else if ((input.RewardPoints.HasValue && input.RewardPoints != customer.RewardPoints) ||
                 (input.MembershipRank != null && input.MembershipRank != customer.MembershipRank))
            return Forbid();

        customer.CustomerName = input.CustomerName.Trim();
        customer.PhoneNumber = input.PhoneNumber;
        customer.Address = input.Address;
        if (!id.HasValue) db.Customers.Add(customer);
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
        return id.HasValue ? NoContent() : CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var removed = await db.Customers.Where(x => x.CustomerId == id).ExecuteDeleteAsync(ct);
        return removed == 0 ? NotFound() : NoContent();
    }
}
