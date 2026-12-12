using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddBrandsBatchesOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BrandId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    BrandId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BrandName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.BrandId);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(19,2)", nullable: false, computedColumnSql: "[TotalAmount] - [Discount]", stored: true),
                    PaymentMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.CheckConstraint("CK_Orders_Discount", "[Discount] >= 0 AND [Discount] <= [TotalAmount]");
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ProductBatches",
                columns: table => new
                {
                    BatchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ManufactureDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ImportPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductBatches", x => x.BatchId);
                    table.CheckConstraint("CK_ProductBatches_Dates", "[ExpiryDate] > [ManufactureDate]");
                    table.CheckConstraint("CK_ProductBatches_Values", "[Quantity] >= 0 AND [ImportPrice] >= 0");
                    table.ForeignKey(
                        name: "FK_ProductBatches_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_BrandId",
                table: "Products",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Brands_BrandName",
                table: "Brands",
                column: "BrandName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductBatches_BatchCode",
                table: "ProductBatches",
                column: "BatchCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductBatches_ProductId",
                table: "ProductBatches",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Brands_BrandId",
                table: "Products",
                column: "BrandId",
                principalTable: "Brands",
                principalColumn: "BrandId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.Sql("""
                DECLARE @Catalog TABLE (
                    Barcode varchar(12) PRIMARY KEY, Brand nvarchar(100), Specialty nvarchar(100),
                    Made date, Expires date, Cost int
                );
                INSERT @Catalog VALUES
                    ('240000000001', N'Khoai Giòn', N'Khoai tây lát', '20261102','20270502',10500),
                    ('240000000002', N'Cola Phố', N'Nước ngọt có ga', '20261015','20271015',8000),
                    ('240000000003', N'Hạt Mộc', N'Sữa hạt', '20261120','20270520',7500),
                    ('240000000004', N'Lò Bánh Nhỏ', N'Bánh quy nhân kem', '20261001','20270701',12500),
                    ('240000000005', N'Trà Vườn', N'Trà trái cây', '20261101','20270801',9000),
                    ('240000000006', N'Nắng Miền Tây', N'Trái cây sấy dẻo', '20261028','20270428',25000),
                    ('240000000007', N'Bếp Lá Chanh', N'Khô gà ăn liền', '20261201','20270301',17500),
                    ('240000000008', N'Cuộn Cay', N'Bánh tráng cuộn', '20261205','20270105',11000),
                    ('240000000009', N'Bữa Sáng 24h', N'Sandwich tươi', '20261212','20261214',16000),
                    ('240000000010', N'Mì Khuya', N'Mì ly ăn liền', '20261111','20270511',9500),
                    ('240000000011', N'Kem Mây', N'Kem ốc quế', '20260930','20270930',12000),
                    ('240000000012', N'Trứng Sữa', N'Pudding bảo quản lạnh', '20261209','20261223',6500),
                    ('240000000013', N'Cam Vàng', N'Nước ép trái cây', '20261208','20270108',14000),
                    ('240000000014', N'Bù Khoáng', N'Nước điện giải', '20261010','20271010',10500),
                    ('240000000015', N'Vườn Mát', N'Nước thảo mộc', '20261103','20271103',6800);

                INSERT dbo.Brands (BrandName, Description)
                SELECT Brand, Specialty FROM @Catalog ORDER BY Barcode;

                UPDATE p SET BrandId = b.BrandId
                FROM dbo.Products p JOIN @Catalog s ON s.Barcode = p.Barcode
                JOIN dbo.Brands b ON b.BrandName = s.Brand;

                INSERT dbo.ProductBatches (BatchCode, ProductId, ManufactureDate, ExpiryDate, Quantity, ImportPrice)
                SELECT CONCAT('SD-', p.ProductId, '-', CONVERT(char(8),s.Made,112)),
                       p.ProductId, s.Made, s.Expires, p.StockQuantity, s.Cost
                FROM dbo.Products p JOIN @Catalog s ON s.Barcode = p.Barcode;

                DECLARE @Missing int = 15 - (SELECT COUNT(*) FROM dbo.Customers);
                IF @Missing > 0
                    INSERT dbo.Customers (CustomerName, PhoneNumber, Address, RewardPoints, MembershipRank)
                    SELECT TOP (@Missing) s.FullName, s.Phone, s.District, s.Points, s.RankName
                    FROM (VALUES
                        (N'Phạm Minh Anh','0900000101',N'Bình Thạnh',65,N'Bạc'),
                        (N'Võ Hoàng Nam','0900000102',N'Gò Vấp',15,N'Chuẩn'),
                        (N'Nguyễn Thu Hà','0900000103',N'Tân Bình',180,N'Vàng'),
                        (N'Trần Gia Bảo','0900000104',N'Quận 1',20,N'Chuẩn'),
                        (N'Lê Ngọc Mai','0900000105',N'Quận 3',90,N'Bạc'),
                        (N'Đặng Quốc Huy','0900000106',N'Quận 7',12,N'Chuẩn'),
                        (N'Bùi Thanh Trúc','0900000107',N'Phú Nhuận',220,N'Vàng'),
                        (N'Hồ Anh Khoa','0900000108',N'Thủ Đức',5,N'Chuẩn'),
                        (N'Đỗ Minh Châu','0900000109',N'Quận 10',75,N'Bạc'),
                        (N'Phan Hải Đăng','0900000110',N'Bình Tân',25,N'Chuẩn'),
                        (N'Vũ Bảo Ngọc','0900000111',N'Tân Phú',160,N'Vàng'),
                        (N'Đinh Tuấn Kiệt','0900000112',N'Quận 5',55,N'Bạc'),
                        (N'Mai Lan Anh','0900000113',N'Quận 6',5,N'Chuẩn'),
                        (N'Tạ Hồng Nhung','0900000114',N'Quận 8',10,N'Chuẩn'),
                        (N'Đào Quang Minh','0900000115',N'Quận 11',30,N'Chuẩn')
                    ) s(FullName, Phone, District, Points, RankName)
                    WHERE NOT EXISTS (SELECT 1 FROM dbo.Customers c WHERE c.PhoneNumber = s.Phone)
                    ORDER BY s.Phone;

                WITH Members AS (
                    SELECT CustomerId, ROW_NUMBER() OVER (ORDER BY CustomerId) AS Position FROM dbo.Customers
                )
                INSERT dbo.Orders (OrderNumber, CustomerId, OrderDate, TotalAmount, Discount, PaymentMethod, Status)
                SELECT CONCAT('SD-261211-', s.Seq), c.CustomerId, DATEADD(minute, s.MinuteOfDay, CAST('20261211' AS datetime2)),
                       s.Total, s.Discount, s.Payment, N'Đã thanh toán'
                FROM (VALUES
                    ('001',  24,  1, 26000,    0, N'Tiền mặt'),
                    ('002', 105,  2, 42000, 2000, N'Chuyển khoản'),
                    ('003', 242,  3, 15000,    0, N'Tiền mặt'),
                    ('004', 370,  4, 33000,    0, N'Ví điện tử'),
                    ('005', 435,  5, 48000, 3000, N'Chuyển khoản'),
                    ('006', 523,  6, 27000,    0, N'Tiền mặt'),
                    ('007', 617,  7, 60000, 5000, N'Ví điện tử'),
                    ('008', 702,  8, 35000,    0, N'Chuyển khoản'),
                    ('009', 781,  9, 44000, 2000, N'Tiền mặt'),
                    ('010', 890, 10, 25000,    0, N'Ví điện tử'),
                    ('011', 963, 11, 31000,    0, N'Tiền mặt'),
                    ('012',1062, 12, 52000, 2000, N'Chuyển khoản'),
                    ('013',1145, 13, 75000, 5000, N'Ví điện tử'),
                    ('014',1290, 14, 28000,    0, N'Tiền mặt'),
                    ('015',1425, 15, 39000,    0, N'Chuyển khoản')
                ) s(Seq, MinuteOfDay, MemberPosition, Total, Discount, Payment)
                JOIN Members c ON c.Position = s.MemberPosition;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Brands_BrandId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Brands");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "ProductBatches");

            migrationBuilder.DropIndex(
                name: "IX_Products_BrandId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "BrandId",
                table: "Products");
        }
    }
}
