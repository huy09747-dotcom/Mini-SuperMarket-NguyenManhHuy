using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations;

public partial class CompleteSampleCustomerAddresses : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        UpdateAddresses(migrationBuilder, restore: false);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        UpdateAddresses(migrationBuilder, restore: true);

    // Địa chỉ nhận hàng mẫu tại các địa điểm công cộng. Không ghi đè địa chỉ người dùng đã sửa.
    // Dùng số điện thoại và tên vì ID có thể khác nhau giữa các bản cài đặt.
    private static void UpdateAddresses(MigrationBuilder migrationBuilder, bool restore)
    {
        var source = restore ? "FullAddress" : "OldAddress";
        var target = restore ? "OldAddress" : "FullAddress";
        migrationBuilder.Sql($"""
            UPDATE c SET Address = s.{target}
            FROM dbo.Customers AS c
            JOIN (VALUES
                ('0901122334', N'Nguyễn Văn A', N'Quận 1, TP. HCM', N'92 Nguyễn Trãi, phường Bến Thành, TP. Hồ Chí Minh'),
                ('0918877665', N'Trần Thị B', N'Quận 3, TP. HCM', N'82 Bà Huyện Thanh Quan, phường Nhiêu Lộc, TP. Hồ Chí Minh'),
                ('0983344556', N'Lê Văn C', N'Quận Gò Vấp, TP. HCM', N'332 Quang Trung, phường Gò Vấp, TP. Hồ Chí Minh'),
                ('0900000101', N'Phạm Minh Anh', N'Bình Thạnh', N'134 Lê Văn Duyệt, phường Gia Định, TP. Hồ Chí Minh'),
                ('0900000102', N'Võ Hoàng Nam', N'Gò Vấp', N'23 Nguyễn Thái Sơn, phường Hạnh Thông, TP. Hồ Chí Minh'),
                ('0900000103', N'Nguyễn Thu Hà', N'Tân Bình', N'291 Lê Văn Sỹ, phường Tân Sơn Hòa, TP. Hồ Chí Minh'),
                ('0900000104', N'Trần Gia Bảo', N'Quận 1', N'30 Phùng Khắc Khoan, phường Tân Định, TP. Hồ Chí Minh'),
                ('0900000105', N'Lê Ngọc Mai', N'Quận 3', N'611/20 Điện Biên Phủ, phường Bàn Cờ, TP. Hồ Chí Minh'),
                ('0900000106', N'Đặng Quốc Huy', N'Quận 7', N'1203 Huỳnh Tấn Phát, phường Phú Thuận, TP. Hồ Chí Minh'),
                ('0900000107', N'Bùi Thanh Trúc', N'Phú Nhuận', N'159 Nguyễn Văn Trỗi, phường Phú Nhuận, TP. Hồ Chí Minh'),
                ('0900000108', N'Hồ Anh Khoa', N'Thủ Đức', N'17 Chân Lý, phường Thủ Đức, TP. Hồ Chí Minh'),
                ('0900000109', N'Đỗ Minh Châu', N'Quận 10', N'1A Thành Thái, phường Diên Hồng, TP. Hồ Chí Minh'),
                ('0900000110', N'Phan Hải Đăng', N'Bình Tân', N'43 đường số 16, phường Bình Tân, TP. Hồ Chí Minh'),
                ('0900000111', N'Vũ Bảo Ngọc', N'Tân Phú', N'70A Thoại Ngọc Hầu, phường Tân Phú, TP. Hồ Chí Minh'),
                ('0900000112', N'Đinh Tuấn Kiệt', N'Quận 5', N'780 Trần Hưng Đạo, phường An Đông, TP. Hồ Chí Minh')
            ) AS s(Phone, FullName, OldAddress, FullAddress)
              ON c.PhoneNumber = s.Phone AND c.CustomerName = s.FullName
            WHERE c.Address = s.{source};
            """);
    }
}
