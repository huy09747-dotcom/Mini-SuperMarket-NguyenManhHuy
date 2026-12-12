using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var customer = modelBuilder.Entity<Customer>();
        customer.HasIndex(c => c.PhoneNumber).IsUnique();
        customer.Property(c => c.PhoneNumber).HasColumnType("varchar(15)");
        customer.Property(c => c.RewardPoints).HasDefaultValue(0);
        customer.Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
        customer.HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" });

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