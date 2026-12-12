using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261212040000_AddSnackDrinkCategories")]
public class AddSnackDrinkCategories : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO dbo.Categories (CategoryName, Description)
            SELECT seed.CategoryName, seed.Description
            FROM (VALUES
                (N'Trái cây sấy', N'Mít sấy, chuối sấy giòn, xoài sấy dẻo'),
                (N'Khô gà và khô bò', N'Khô gà lá chanh, bò khô sợi, bò miếng'),
                (N'Hải sản ăn liền', N'Mực cán, cá cơm rim, cá viên sấy'),
                (N'Bánh tráng ăn vặt', N'Bánh tráng trộn, bánh tráng cuộn, bánh tráng bơ'),
                (N'Bắp rang', N'Bắp rang bơ, caramel, phô mai'),
                (N'Bánh mì và sandwich', N'Bánh mì kẹp, sandwich trứng, bánh mì bơ tỏi'),
                (N'Mì và phở ly', N'Mì ly, phở bò ăn liền, miến ly'),
                (N'Cơm nắm và cơm cuộn', N'Cơm nắm cá ngừ, cơm cuộn rong biển'),
                (N'Đồ ăn nóng tại quầy', N'Xúc xích nướng, bánh bao hấp, cá viên chiên'),
                (N'Kem lạnh', N'Kem que, kem ốc quế, kem hộp nhỏ'),
                (N'Thạch và pudding', N'Thạch trái cây, pudding trứng, rau câu dừa'),
                (N'Nước ép trái cây', N'Nước cam, ép táo, ép ổi đóng chai'),
                (N'Nước thể thao', N'Nước bù điện giải vị chanh, cam, bưởi'),
                (N'Đồ uống thảo mộc', N'Nước sâm, nước nha đam, nước bí đao'),
                (N'Sinh tố', N'Sinh tố bơ, xoài, dâu xay tại quầy')
            ) AS seed(CategoryName, Description)
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.Categories AS c WHERE c.CategoryName = seed.CategoryName
            );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Các nhóm có thể đã được cửa hàng sử dụng hoặc có sẵn trước khi chạy migration.
        // Giữ dữ liệu khi quay về phiên bản trước. Up kiểm tra trùng tên khi chạy lại.
    }
}
