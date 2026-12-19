using System.Text.Json;
using Microsoft.AspNetCore.Identity;

namespace MiniSupermarket.API.Services;

// Dữ liệu của một máy chạy API. Không đặt tệp tài khoản trong mã nguồn hoặc wwwroot.
public sealed class StoreFiles(IConfiguration configuration)
{
    public string Root { get; } = configuration["StoreDataPath"] ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MiniSupermarket", "Buoi04");
}

public sealed record Account(string Username, string FullName, string Role, bool IsActive,
    string PasswordHash, Guid SessionId);

public sealed class AccountStore
{
    private readonly string path;
    private readonly PasswordHasher<string> hasher = new();
    private readonly Lock gate = new();
    private List<Account> accounts;

    public AccountStore(StoreFiles files, IWebHostEnvironment environment)
    {
        Directory.CreateDirectory(files.Root);
        path = Path.Combine(files.Root, "accounts.json");
        if (File.Exists(path))
        {
            accounts = JsonSerializer.Deserialize<List<Account>>(File.ReadAllText(path))
                ?? throw new InvalidDataException("Tệp tài khoản không hợp lệ.");
            return;
        }

        if (!environment.IsDevelopment())
            throw new InvalidOperationException("Chỉ khởi tạo tài khoản thực hành trong môi trường Development.");

        accounts = [];
        (string Username, string Name, string Role)[] samples =
        [
            ("admin01", "Nguyễn Quản Trị", "Admin"),
            ("admin02", "Trần Giám Đốc", "Admin"),
            ("cashier01", "Lê Thu Ngân", "Cashier"),
            ("cashier02", "Phạm Bán Hàng", "Cashier"),
            ("cashier03", "Hoàng Thu Ngân", "Cashier"),
            ("cashier04", "Vũ Thị Quầy", "Cashier"),
            ("cashier05", "Đỗ Bán Lẻ", "Cashier"),
            ("ware01", "Ngô Quản Kho", "Warehouse"),
            ("ware02", "Bùi Kiểm Kê", "Warehouse"),
            ("ware03", "Dương Thủ Kho", "Warehouse"),
            ("ware04", "Lý Nhập Hàng", "Warehouse"),
            ("admin_backup", "Đặng Hỗ Trợ", "Admin"),
            ("cashier06", "Hồ Ca Chiều", "Cashier"),
            ("ware05", "Trương Vận Chuyển", "Warehouse"),
            ("supervisor", "Mai Giám Sát", "Admin")
        ];
        Save(samples.Select(s => NewAccount(s.Username, s.Name, s.Role, "123456")).ToList());
    }

    private Account NewAccount(string username, string fullName, string role, string password) =>
        new(username, fullName, role, true, hasher.HashPassword(username, password), Guid.NewGuid());

    private void Save(List<Account> next)
    {
        File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(next));
        File.Move(path + ".tmp", path, true);
        accounts = next;
    }

    public Account[] List()
    {
        lock (gate) return accounts.ToArray();
    }

    public Account? Find(string? username)
    {
        lock (gate) return accounts.Find(a => a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
    }

    public Account? Authenticate(string username, string password)
    {
        var user = Find(username.Trim());
        return user is { IsActive: true } &&
            hasher.VerifyHashedPassword(user.Username, user.PasswordHash, password) != PasswordVerificationResult.Failed
            ? user : null;
    }

    public bool Create(string username, string name, string role, string password)
    {
        lock (gate)
        {
            if (Find(username) != null) return false;
            Save([.. accounts, NewAccount(username, name, role, password)]);
            return true;
        }
    }

    // Đổi trạng thái hoặc mật khẩu đều thu hồi các JWT đã cấp.
    public bool Update(string username, string? password = null, bool? active = null)
    {
        lock (gate)
        {
            var current = Find(username);
            if (current == null) return false;
            var updated = current with
            {
                IsActive = active ?? current.IsActive,
                PasswordHash = password == null ? current.PasswordHash : hasher.HashPassword(current.Username, password),
                SessionId = Guid.NewGuid()
            };
            Save(accounts.Select(a => a == current ? updated : a).ToList());
            return true;
        }
    }
}
