using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Cashier")]
[Route("api")]
public class StoreReportsController(SupermarketDbContext db) : ControllerBase
{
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
                       batch.BatchId, batch.BatchCode, batch.ProductId, product.ProductName,
                       batch.ManufactureDate, batch.ExpiryDate, batch.Quantity, batch.ImportPrice
                   };
        return Ok(await rows.ToListAsync(ct));
    }

    [HttpGet("orders")]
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
