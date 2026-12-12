using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public class Brand
{
    public int BrandId { get; set; }
    [Required, StringLength(100)]
    public string BrandName { get; set; } = "";
    [StringLength(255)]
    public string? Description { get; set; }
}
