using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/reports"), Authorize(Roles = "Admin")]
public class ReportsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet("daily")]
    public async Task<IActionResult> Daily([FromQuery] DateOnly date, CancellationToken ct)
    {
        if (date == default || date == DateOnly.MaxValue)
            return BadRequest(new { message = "Vui lòng chọn ngày báo cáo hợp lệ." });
        var start = date.ToDateTime(TimeOnly.MinValue);
        var end = start.AddDays(1);
        var orders = await db.Orders.AsNoTracking()
            .Where(o => o.OrderDate >= start && o.OrderDate < end && o.Status == "Đã thanh toán")
            .Select(o => new { o.FinalAmount, o.ReceiptJson }).ToListAsync(ct);

        var items = new List<SaleLine>();
        var withDetails = 0;
        foreach (var order in orders)
        {
            if (order.ReceiptJson == null) continue;
            var receipt = JsonSerializer.Deserialize<Receipt>(order.ReceiptJson);
            if (receipt == null) continue;
            items.AddRange(receipt.Items);
            withDetails++;
        }
        var best = items.GroupBy(i => i.ProductId)
            .Select(group => new { Name = group.First().ProductName, Sold = group.Sum(i => (long)i.Quantity) })
            .OrderByDescending(g => g.Sold).ThenBy(g => g.Name).FirstOrDefault();
        return Ok(new
        {
            TotalOrders = orders.Count, TotalRevenue = orders.Sum(o => o.FinalAmount),
            BestSeller = best?.Name, Quantity = best?.Sold ?? 0, WithDetails = withDetails
        });
    }
}
