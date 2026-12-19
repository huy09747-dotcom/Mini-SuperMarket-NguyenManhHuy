using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models;

public class Order
{
    public int OrderId { get; set; }
    // Chỉ API thanh toán ghi chi tiết. Không nhận nội dung này từ form hóa đơn thủ công.
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ReceiptJson { get; set; }
    [Required, StringLength(40)]
    public string OrderNumber { get; set; } = "";
    public int? CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    [Column(TypeName = "decimal(19,2)")]
    public decimal FinalAmount { get; private set; }
    [Required, StringLength(30)]
    public string PaymentMethod { get; set; } = "";
    [Required, StringLength(30)]
    public string Status { get; set; } = "";
}
