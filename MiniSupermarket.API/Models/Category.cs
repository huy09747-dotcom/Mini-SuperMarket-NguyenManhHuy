using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Nhóm hàng hóa trong siêu thị mini
    public class Category
    {
        // Mã định danh nhóm hàng (Khóa chính)
        public int CategoryId { get; set; }
        // Tên nhóm hàng (Bắt buộc, không được để trống)
        [Required, StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;
        // Mô tả chi tiết về nhóm hàng (Có thể để trống)
        [StringLength(255)]
        public string? Description { get; set; }

        [JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
