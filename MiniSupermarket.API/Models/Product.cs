using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models;

public class Product
{
    public int ProductId { get; set; }
    [Required, StringLength(50)]
    public string Barcode { get; set; } = "";
    [Required, StringLength(150)]
    public string ProductName { get; set; } = "";
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public int? BrandId { get; set; }
    public Category? Category { get; set; }

    // Giữ số 0 đầu để 1, 01 và 001 cùng trỏ đến một sản phẩm.
    internal static string? NormalizeBarcode(string value)
    {
        var code = value.Trim();
        return code.Length is >= 1 and <= 3 && code.All(char.IsAsciiDigit)
            ? code.PadLeft(3, '0') : null;
    }
}
