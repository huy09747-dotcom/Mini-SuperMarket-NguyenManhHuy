using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public class Customer
{
    public int CustomerId { get; set; }
    [Required, StringLength(100, MinimumLength = 2)]
    public string CustomerName { get; set; } = string.Empty;
    [Required, RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")]
    public string PhoneNumber { get; set; } = string.Empty;
    [StringLength(200)]
    public string? Address { get; set; }
    [Range(0, 1000000)]
    public int RewardPoints { get; set; }
    [StringLength(50)]
    public string MembershipRank { get; set; } = "Chuẩn";
}
