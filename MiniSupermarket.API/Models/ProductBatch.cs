using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models;

public class ProductBatch
{
    public int BatchId { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; } = [];
    [Required, StringLength(40)]
    public string BatchCode { get; set; } = "";
    public int ProductId { get; set; }
    public DateOnly ManufactureDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal ImportPrice { get; set; }
}
