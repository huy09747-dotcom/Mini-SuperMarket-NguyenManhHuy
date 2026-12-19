using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261219093000_ShortenProductBarcodes")]
public class ShortenProductBarcodes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Đổi sau khi các migration Buổi 3 đã ghép thương hiệu và lô theo mã cũ.
        migrationBuilder.Sql("""
            IF EXISTS (
                SELECT 1
                FROM dbo.Products AS p
                INNER JOIN dbo.Products AS other ON other.ProductId <> p.ProductId
                WHERE p.Barcode LIKE '2400000000[0-1][0-9]' AND p.Barcode BETWEEN '240000000001' AND '240000000015'
                  AND (other.Barcode = RIGHT(p.Barcode, 3) OR other.Barcode = p.Barcode)
            )
                THROW 51001, N'Trùng mã vạch khi rút gọn. Hãy kiểm tra bảng Products.', 1;

            UPDATE dbo.Products
            SET Barcode = RIGHT(Barcode, 3)
            WHERE Barcode LIKE '2400000000[0-1][0-9]' AND Barcode BETWEEN '240000000001' AND '240000000015';
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Chỉ khôi phục dải mã mẫu ban đầu, giữ nguyên mã người dùng thêm sau này.
        migrationBuilder.Sql("""
            UPDATE dbo.Products
            SET Barcode = N'240000000' + Barcode
            WHERE Barcode LIKE '0[0-1][0-9]' AND Barcode BETWEEN '001' AND '015';
            """);
    }
}
