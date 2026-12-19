# Siêu thị Mini Snack & Drink 24h

**Buổi 4 · Giao diện WinForms một cửa sổ, bán hàng POS và phân quyền**

Đề tài **Thiết kế Hệ thống Quản lý Bán lẻ ứng dụng Lập trình Bất đồng bộ trong .NET Core — Siêu thị Mini Snack & Drink 24h**.

Nguyễn Mạnh Huy · MSSV 2124110339 · Lớp CCQ2411E · Lập trình Ứng dụng .NET Core (229162)

Các nhánh `Buoi01`, `Buoi02`, `Buoi03`, `Buoi04` lưu từng buổi thực hành. Buổi 4 kế thừa API, dữ liệu SQL Server, JWT và các màn hình quản lý của Buổi 3.

## Chạy bằng Visual Studio

1. Mở `Mini-SuperMarket-NguyenManhHuy.sln` trên Windows với .NET 9 SDK, Windows Forms, ASP.NET Core và SQL Server LocalDB. Chọn nhánh `Buoi04`.
2. Trên máy mới hoặc khi nâng cấp từ Buổi 3, đặt `MiniSupermarket.API` làm Startup Project, mở **Tools → NuGet Package Manager → Package Manager Console**, chọn Default project là `MiniSupermarket.API` rồi chạy `Update-Database`. Sau 5 migration Buổi 3, `ShortenProductBarcodes` đổi mã mẫu thành `001`–`015`. Chạy lại `Update-Database` khi đã cập nhật sẽ không nạp trùng dữ liệu.
3. Chọn profile **https** cho API. Trong **Solution → Properties → Startup Project → Multiple startup projects**, đặt cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start**, đặt API trước WinForms. Bấm **Apply → OK → F5**.
4. Chờ API sẵn sàng ở [Swagger](https://localhost:7213/swagger) rồi đăng nhập WinForms. Nếu API vừa khởi động lại, đăng nhập lại để nhận JWT mới.

Có thể chạy từ thư mục solution bằng hai cửa sổ PowerShell. Cửa sổ thứ nhất chạy API.

```powershell
dotnet run --project MiniSupermarket.API --launch-profile https
```

Cửa sổ thứ hai chạy WinForms.

```powershell
dotnet run --project MiniSupermarket.WinForms
```

## Tài khoản thực hành và phân quyền

Mật khẩu ban đầu của cả 15 tài khoản là `123456`. Chỉ dùng bộ tài khoản này trong môi trường thực hành **Development**. Dùng `admin01` và `cashier01` thay cho các tên đăng nhập cũ của Buổi 3.

| Vai trò | Tài khoản | Màn hình khi đăng nhập | Menu được mở |
| --- | --- | --- | --- |
| Admin (4) | `admin01`, `admin02`, `admin_backup`, `supervisor` | Danh mục | POS, Danh mục, Sản phẩm, Khách hàng, Báo cáo, Tài khoản |
| Cashier (6) | `cashier01` đến `cashier06` | Bán hàng POS | POS, Khách hàng |
| Warehouse (5) | `ware01` đến `ware05` | Sản phẩm | Danh mục, Sản phẩm |

| Nghiệp vụ | Admin | Cashier | Warehouse |
| --- | --- | --- | --- |
| Xem, tìm, thêm, sửa, xóa danh mục và sản phẩm | Có | Không | Có |
| Thương hiệu và lô hàng trong Sản phẩm | Có | Không | Có |
| Tra mã vạch tại POS và thanh toán | Có | Có | Không |
| Tra cứu, thêm và sửa khách hàng | Có | Có | Không |
| Xóa khách hàng | Có | Không | Không |
| Báo cáo doanh thu và quản lý hóa đơn | Có | Không | Không |
| Tạo tài khoản, đặt lại mật khẩu, khóa và mở khóa | Có | Không | Không |

Thu ngân có thể lấy thông tin bán hàng theo mã vạch tại POS. API chặn thu ngân mở danh sách quản lý kho hoặc sửa giá. Hóa đơn POS đã thanh toán được giữ nguyên để khớp với tồn kho và điểm đã cộng. Admin vẫn có thể thêm, sửa và xóa hóa đơn nhập thủ công.

## Kiến trúc WinForms

`FormLogin` gửi yêu cầu bất đồng bộ đến `POST /api/auth/login`. `ApiClientService` gửi JWT qua Bearer header, `SessionManager` giữ tên đăng nhập, họ tên và vai trò trong bộ nhớ. JWT có thời hạn 2 giờ. Khi người dùng đăng xuất, `Program.cs` xóa thông tin phiên và Bearer header rồi mở lại màn hình đăng nhập.

`FormMainShell` có thanh bên `panelSidebar`, thanh tiêu đề và thông tin nhân viên `panelTopHeader` cùng vùng `panelMainContent`. Khi chuyển menu, chương trình đóng và giải phóng form trước, làm nổi bật nút đã chọn, cập nhật tiêu đề và nhúng form con bằng `TopLevel = false`, `FormBorderStyle.None`, `DockStyle.Fill`. Giỏ hàng được giữ trong phiên khi chuyển sang màn hình Khách hàng.

| Form con | Chức năng |
| --- | --- |
| `FormPOS` | Nhập hoặc quét mã, gộp sản phẩm trùng, điều chỉnh số lượng, tra khách, tính tiền thừa, thanh toán F9 và hủy giỏ |
| `FormCategoryManagement` | Quản lý và tìm kiếm danh mục |
| `FormProductManagement` | Tìm theo tên, mã vạch hoặc hãng, lọc nhóm, quản lý giá và tồn kho |
| `FormCustomerManagement` | Tìm theo tên hoặc điện thoại, quản lý thông tin và điểm thành viên |
| `FormQuickReport` | Xem số hóa đơn, doanh thu thực thu và mặt hàng bán chạy theo ngày |
| `FormUserManagement` | Quản lý tài khoản và chọn vai trò khi tạo |
| `StoreReports` và `RecordEditor` | Nhúng Thương hiệu, Lô hàng trong Sản phẩm và Hóa đơn trong Báo cáo. Bấm Thêm hoặc chọn dòng rồi bấm Sửa để nhập liệu ngay bên phải bảng |

`FormMainShell` ẩn các nút ngoài quyền và kiểm tra lại vai trò khi mở form. Riêng báo cáo còn kiểm tra quyền trước khi tải dữ liệu. API kiểm tra vai trò độc lập qua `[Authorize]`. Khóa hoặc đặt lại mật khẩu làm mất hiệu lực các JWT đã cấp cho tài khoản đó. Admin không thể tự khóa mình.

## Lưu dữ liệu với đúng 6 bảng nghiệp vụ

API dùng EF Core 9 trên `(localdb)\MSSQLLocalDB`, database `NguyenManhHuyMiniSupermarketDb`, Windows Authentication. Chuỗi kết nối nằm trong `MiniSupermarket.API/appsettings.json`. Buổi 4 giữ nguyên cấu trúc cả 6 bảng. Migration rút gọn mã chỉ cập nhật giá trị `Products.Barcode`.

| Bảng | Dữ liệu |
| --- | --- |
| `Categories` | Nhóm hàng |
| `Products` | Sản phẩm, mã vạch, giá và tồn kho |
| `Customers` | Khách hàng, hạng thẻ và điểm |
| `Brands` | Thương hiệu |
| `ProductBatches` | Số lượng và hạn dùng của từng lô |
| `Orders` | Hóa đơn, khách hàng, tổng tiền, giảm giá, thực thu, phương thức và trạng thái thanh toán |

`__EFMigrationsHistory` là bảng kỹ thuật có sẵn của EF Core. Có thể kiểm tra trong SSMS bằng truy vấn sau.

```sql
USE NguyenManhHuyMiniSupermarketDb;
SELECT name FROM sys.tables WHERE name <> '__EFMigrationsHistory' ORDER BY name;
SELECT ProductName, Barcode, Price, StockQuantity FROM Products ORDER BY ProductId;
SELECT OrderNumber, OrderDate, FinalAmount, Status FROM Orders ORDER BY OrderId DESC;
```

Để giữ nguyên 6 bảng, API lưu hai loại tệp trong `%LOCALAPPDATA%\MiniSupermarket\Buoi04` của tài khoản Windows chạy API. Có thể đổi thư mục qua cấu hình `StoreDataPath`.

- `accounts.json` chứa các tài khoản và mật khẩu đã băm bằng ASP.NET Core Identity PasswordHasher. API tự khởi tạo 15 tài khoản khi sử dụng lần đầu trong Development.
- `receipts\` chứa chi tiết từng hóa đơn POS, gồm nhân viên, tiền nhận và các dòng sản phẩm. Báo cáo chỉ tính dòng khớp với hóa đơn đã ghi nhận trong SQL Server.

Các tệp cục bộ này nằm ngoài Git. Khi chuyển máy, sao lưu cả thư mục dữ liệu cùng database nếu cần giữ tài khoản đã thay đổi và lịch sử bán theo sản phẩm. Các hóa đơn cũ chỉ có tổng tiền vẫn được tính vào doanh thu, nhưng không có dữ liệu để xếp hạng sản phẩm. Báo cáo hiển thị số hóa đơn có chi tiết.

## Kiểm thử trong lớp

### Bán hàng và xem báo cáo

Mã vạch được lưu với 3 chữ số. Tại POS hoặc khi thêm, sửa sản phẩm, có thể nhập `1` thay cho `001` hoặc `16` thay cho `016`. Các mã trùng sau khi thêm số 0 ở đầu sẽ bị từ chối khi tạo sản phẩm.

1. Đăng nhập `cashier01`. Nhập `001`, nhấn **Enter**, sau đó nhập `1` và nhấn **Enter** lần nữa. Với bộ mẫu gốc và lô còn hạn, giỏ có một dòng khoai tây lát phô mai, số lượng 2, tổng 30.000 đồng.
2. Nhập `0901122334` rồi bấm **Tra cứu**, hoặc để trống nếu là khách lẻ. Nhập `50000` ở ô tiền khách đưa. Tiền thừa phải là 20.000 đồng.
3. Nhấn **F9** hoặc **Thanh toán** để ghi giao dịch thật. API kiểm tra giá, số lượng, lô còn hạn và số tiền nhận. Hệ thống ưu tiên lô hết hạn sớm, ghi hóa đơn, trừ tồn kho và cộng 1 điểm cho mỗi 10.000 đồng trọn vẹn khi khách có thẻ. Các cập nhật SQL chạy trong cùng giao dịch.
4. Đăng xuất, đăng nhập `admin01`, mở **Báo cáo → Tổng quan** và chọn ngày bán. So với trước khi bán, số hóa đơn tăng 1, doanh thu tăng 30.000 đồng. Mở **Hóa đơn** để tìm mã vừa ghi. Ngày 11/12/2026 của bộ mẫu ban đầu có 15 hóa đơn với tổng thực thu 561.000 đồng.
5. Đăng nhập `ware01`, xem số lượng tại **Sản phẩm** và **Lô hàng**. Cả hai giảm 2. Kiểm tra không có nút POS, Khách hàng, Tài khoản hay Báo cáo.
6. Thử giỏ trống, thiếu tiền, số điện thoại không tồn tại và số lượng lớn hơn tồn kho. Các lần thanh toán không hợp lệ không được tạo hóa đơn.

### Tài khoản và phân quyền

1. Đăng nhập `admin01` và mở **Tài khoản**. Tạo thử một Cashier, chọn dòng mới và bấm **Khóa tài khoản**. Đăng xuất rồi kiểm tra tài khoản đó không đăng nhập được.
2. Dùng Admin mở khóa tài khoản, nhập mật khẩu mới vào ô **Mật khẩu mới**, chọn dòng và bấm **Đặt lại mật khẩu**. Kiểm tra mật khẩu cũ bị từ chối.
3. Trong Swagger, gọi `POST /api/auth/login`, sao chép giá trị `token` vào **Authorize**. Kiểm tra `GET /api/reports/daily?date=2026-12-11` trả 200 với Admin, 403 với Cashier và Warehouse, 401 nếu chưa đăng nhập.
4. Để chạy 28 kiểm tra quyền và kiểm tra mã vạch tự động, giữ API đang chạy và mở PowerShell tại thư mục solution. Script dùng ba tài khoản mẫu với mật khẩu ban đầu, chỉ đăng nhập và đọc dữ liệu.

```powershell
.\tests\Test-Buoi04.ps1
```
