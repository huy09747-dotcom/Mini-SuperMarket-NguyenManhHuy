using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<ProductBatch> ProductBatches => Set<ProductBatch>();
    public DbSet<Order> Orders => Set<Order>();

    // Dùng cùng một khóa cho các giao dịch ghi kho của cửa hàng. SQL Server tự nhả khi commit hoặc rollback.
    public async Task<bool> TryLockStockAsync(CancellationToken ct)
    {
        var result = await Database.SqlQueryRaw<int>("""
            DECLARE @status int;
            EXEC @status = sys.sp_getapplock
                @Resource = N'MiniSupermarket.Stock', @LockMode = 'Exclusive',
                @LockOwner = 'Transaction', @LockTimeout = 10000;
            SELECT @status AS [Value];
            """).ToListAsync(ct);
        return result.Single() >= 0;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>().HasIndex(b => b.BrandName).IsUnique();
        modelBuilder.Entity<Product>().HasOne<Brand>().WithMany()
            .HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.SetNull);

        var batch = modelBuilder.Entity<ProductBatch>();
        batch.HasKey(b => b.BatchId);
        batch.HasIndex(b => b.BatchCode).IsUnique();
        batch.HasOne<Product>().WithMany().HasForeignKey(b => b.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        batch.ToTable(t =>
        {
            t.HasCheckConstraint("CK_ProductBatches_Dates", "[ExpiryDate] > [ManufactureDate]");
            t.HasCheckConstraint("CK_ProductBatches_Values", "[Quantity] >= 0 AND [ImportPrice] >= 0");
        });

        var order = modelBuilder.Entity<Order>();
        order.HasIndex(o => o.OrderNumber).IsUnique();
        order.HasOne<Customer>().WithMany().HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);
        order.Property(o => o.FinalAmount).HasComputedColumnSql("[TotalAmount] - [Discount]", stored: true);
        order.ToTable(t => t.HasCheckConstraint("CK_Orders_Discount",
            "[Discount] >= 0 AND [Discount] <= [TotalAmount]"));

        var customer = modelBuilder.Entity<Customer>();
        customer.HasIndex(c => c.PhoneNumber).IsUnique();
        customer.Property(c => c.PhoneNumber).HasColumnType("varchar(15)");
        customer.Property(c => c.RewardPoints).HasDefaultValue(0);
        customer.Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
        customer.HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "92 Nguyễn Trãi, phường Bến Thành, TP. Hồ Chí Minh", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "82 Bà Huyện Thanh Quan, phường Nhiêu Lộc, TP. Hồ Chí Minh", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "332 Quang Trung, phường Gò Vấp, TP. Hồ Chí Minh", RewardPoints = 10, MembershipRank = "Chuẩn" });

        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Snack mặn", Description = "Khoai tây lát, rong biển, hạt rang" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát", Description = "Nước ngọt, nước khoáng, nước tăng lực" },
            new Category { CategoryId = 3, CategoryName = "Sữa và đồ uống dinh dưỡng", Description = "Sữa tươi, sữa hạt, sữa chua uống" },
            new Category { CategoryId = 4, CategoryName = "Bánh và kẹo", Description = "Bánh quy, sô-cô-la, kẹo dẻo" },
            new Category { CategoryId = 5, CategoryName = "Trà và cà phê", Description = "Trà đóng chai, cà phê lon" });
    }
}
