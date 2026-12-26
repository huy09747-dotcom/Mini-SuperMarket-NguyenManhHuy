using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

public sealed record ProductLookupDto(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity);
public sealed record ProductSnapshotDto(int TotalLoaded, string CachedAt, List<ProductLookupDto> Data);
public sealed record CategoryCountDto(int CategoryId, string CategoryName, int Total);

[ApiController]
[TypeFilter<AdoProductErrorFilter>]
[Route("api/ado-products")]
public class AdoProductController(IConfiguration configuration) : ControllerBase
{
    private readonly string connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Thiếu chuỗi kết nối DefaultConnection.");

    private const string InventorySql = """
        SELECT p.ProductId, p.Barcode, p.ProductName, p.Price, p.StockQuantity
        FROM dbo.Products AS p
        """;

    // POS chỉ bán từ các lô đã sản xuất và còn hạn, kể cả khi Admin đứng quầy.
    private const string PosSql = """
        SELECT p.ProductId, p.Barcode, p.ProductName, p.Price,
               COALESCE((SELECT SUM(b.Quantity) FROM dbo.ProductBatches AS b
                         WHERE b.ProductId = p.ProductId AND b.ManufactureDate <= @Today
                           AND b.ExpiryDate >= @Today), 0) AS StockQuantity
        FROM dbo.Products AS p
        """;

    private static SqlCommand LookupCommand(SqlConnection connection, bool forPos)
    {
        var command = new SqlCommand(forPos ? PosSql : InventorySql, connection);
        if (forPos)
            command.Parameters.Add("@Today", SqlDbType.Date).Value = DateTime.Today;
        return command;
    }

    private static ProductLookupDto ReadProduct(SqlDataReader reader) =>
        new(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetDecimal(3), reader.GetInt32(4));

    [HttpGet("barcode/{barcode}")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<ActionResult<ProductLookupDto>> GetProductByBarcode(
        string barcode, CancellationToken ct, [FromQuery] bool forPos = false)
    {
        var input = barcode.Trim();
        var code = Product.NormalizeBarcode(input);
        if (code is null)
        {
            if (input.Length != 12 || !input.All(char.IsAsciiDigit))
                return BadRequest(new { message = "Nhập mã vạch gồm 1 đến 3 chữ số hoặc mã 12 số của bài thực hành." });

            // Chỉ ánh xạ mã mẫu được cấu hình. Không cắt ba số cuối của một mã bất kỳ.
            code = configuration[$"AdoProducts:BarcodeAliases:{input}"] ?? input;
        }

        forPos = forPos || User.IsInRole("Cashier");
        await using var connection = new SqlConnection(connectionString);
        await using var command = LookupCommand(connection, forPos);
        command.CommandText += " WHERE p.Barcode = @Barcode";
        command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = code;

        await connection.OpenAsync(ct);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, ct);
        if (!await reader.ReadAsync(ct))
            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch {input}." });

        var product = ReadProduct(reader);
        if (forPos && product.Price <= 0)
            return Conflict(new { message = "Sản phẩm chưa được Admin đặt giá bán." });
        return Ok(product);
    }

    [HttpGet("disconnected-cache")]
    [Authorize(Roles = "Admin,Cashier")]
    public ActionResult<ProductSnapshotDto> GetProductsDisconnected([FromQuery] bool forPos = false)
    {
        forPos = forPos || User.IsInRole("Cashier");
        using var table = new DataTable("CachedProducts");
        using (var connection = new SqlConnection(connectionString))
        using (var command = LookupCommand(connection, forPos))
        using (var adapter = new SqlDataAdapter(command))
        {
            command.CommandText += forPos ? " ORDER BY p.Barcode" : " ORDER BY p.ProductId";
            // Kết nối đang đóng nên Fill tự mở, nạp dữ liệu rồi đóng lại.
            adapter.Fill(table);
        }

        // Duyệt bản sao trong RAM sau khi đã giải phóng kết nối.
        var data = new List<ProductLookupDto>(table.Rows.Count);
        foreach (DataRow row in table.Rows)
        {
            data.Add(new ProductLookupDto((int)row["ProductId"], (string)row["Barcode"],
                (string)row["ProductName"], (decimal)row["Price"], (int)row["StockQuantity"]));
        }

        return new ProductSnapshotDto(data.Count, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), data);
    }

    [HttpGet("filter-stock")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<ActionResult<List<ProductLookupDto>>> FilterStock(
        CancellationToken ct, [FromQuery, Range(0, int.MaxValue)] int minStock = 50)
    {
        const string sql = InventorySql + " WHERE p.StockQuantity <= @MinStock ORDER BY p.StockQuantity, p.ProductId";
        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;

        await connection.OpenAsync(ct);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var products = new List<ProductLookupDto>();
        while (await reader.ReadAsync(ct))
            products.Add(ReadProduct(reader));
        return Ok(products);
    }

    [HttpGet("count-by-category")]
    [Authorize(Roles = "Admin,Warehouse")]
    public ActionResult<List<CategoryCountDto>> CountByCategory()
    {
        const string sql = """
            SELECT p.CategoryId, c.CategoryName, COUNT(*) AS Total
            FROM dbo.Products AS p
            INNER JOIN dbo.Categories AS c ON c.CategoryId = p.CategoryId
            GROUP BY p.CategoryId, c.CategoryName
            ORDER BY p.CategoryId
            """;

        using var table = new DataTable("CategoryCounts");
        using (var connection = new SqlConnection(connectionString))
        using (var adapter = new SqlDataAdapter(sql, connection))
            adapter.Fill(table);

        return table.AsEnumerable().Select(row => new CategoryCountDto(
            (int)row["CategoryId"], (string)row["CategoryName"], (int)row["Total"])).ToList();
    }
}

// Cùng một phản hồi cho bốn API, chỉ ghi chi tiết lỗi SQL ở máy chủ.
internal sealed class AdoProductErrorFilter(ILogger<AdoProductController> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not SqlException error) return;

        logger.LogError(error, "Lỗi truy vấn sản phẩm tại {Action}", context.ActionDescriptor.DisplayName);
        context.Result = new ObjectResult(new { message = "Không thể đọc dữ liệu sản phẩm. Vui lòng thử lại." })
        {
            StatusCode = StatusCodes.Status500InternalServerError
        };
        context.ExceptionHandled = true;
    }
}
