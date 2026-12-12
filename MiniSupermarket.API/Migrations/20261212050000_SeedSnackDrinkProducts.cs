using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261212050000_SeedSnackDrinkProducts")]
public class SeedSnackDrinkProducts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DELETE c FROM dbo.Categories AS c
            JOIN (VALUES
                (N'Hải sản ăn liền', N'Mực cán, cá cơm rim, cá viên sấy'),
                (N'Bắp rang', N'Bắp rang bơ, caramel, phô mai'),
                (N'Cơm nắm và cơm cuộn', N'Cơm nắm cá ngừ, cơm cuộn rong biển'),
                (N'Đồ ăn nóng tại quầy', N'Xúc xích nướng, bánh bao hấp, cá viên chiên'),
                (N'Sinh tố', N'Sinh tố bơ, xoài, dâu xay tại quầy')
            ) AS unused(Name, Description) ON c.CategoryName = unused.Name AND c.Description = unused.Description
            WHERE NOT EXISTS (SELECT 1 FROM dbo.Products p WHERE p.CategoryId = c.CategoryId);

            INSERT INTO dbo.Products (Barcode, ProductName, Price, StockQuantity, CategoryId)
            SELECT s.Barcode, s.ProductName, s.Price, s.StockQuantity, matched.CategoryId
            FROM (VALUES
                ('240000000001', N'Khoai tây lát vị phô mai 60 g', 15000, 42, N'Snack mặn'),
                ('240000000002', N'Nước ngọt cola 330 ml', 12000, 60, N'Nước giải khát'),
                ('240000000003', N'Sữa hạt óc chó 180 ml', 11000, 32, N'Sữa và đồ uống dinh dưỡng'),
                ('240000000004', N'Bánh quy nhân kem 120 g', 18000, 25, N'Bánh và kẹo'),
                ('240000000005', N'Trà đào ít đường 450 ml', 13000, 48, N'Trà và cà phê'),
                ('240000000006', N'Xoài sấy dẻo 100 g', 35000, 18, N'Trái cây sấy'),
                ('240000000007', N'Khô gà lá chanh 50 g', 25000, 24, N'Khô gà và khô bò'),
                ('240000000008', N'Bánh tráng cuộn bơ 80 g', 16000, 20, N'Bánh tráng ăn vặt'),
                ('240000000009', N'Sandwich trứng 100 g', 22000, 10, N'Bánh mì và sandwich'),
                ('240000000010', N'Mì ly tôm chua cay 67 g', 14000, 36, N'Mì và phở ly'),
                ('240000000011', N'Kem ốc quế vani 75 g', 18000, 16, N'Kem lạnh'),
                ('240000000012', N'Pudding trứng 90 g', 10000, 14, N'Thạch và pudding'),
                ('240000000013', N'Nước ép cam 350 ml', 20000, 22, N'Nước ép trái cây'),
                ('240000000014', N'Nước điện giải vị chanh 500 ml', 15000, 28, N'Nước thể thao'),
                ('240000000015', N'Nước bí đao 330 ml', 10000, 30, N'Đồ uống thảo mộc')
            ) AS s(Barcode, ProductName, Price, StockQuantity, CategoryName)
            CROSS APPLY (SELECT TOP (1) CategoryId FROM dbo.Categories
                         WHERE CategoryName = s.CategoryName ORDER BY CategoryId) AS matched
            WHERE NOT EXISTS (SELECT 1 FROM dbo.Products p WHERE p.Barcode = s.Barcode);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Giữ dữ liệu kinh doanh khi hạ phiên bản. Up đối chiếu mã vạch khi chạy lại.
    }
}
