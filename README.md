# Siêu thị Mini Snack & Drink 24h

**Buổi 5 · Tiết 2 — Tra mã vạch và kiểm tra tồn kho bằng ADO.NET**

Đề tài **Thiết kế Hệ thống Quản lý Bán lẻ ứng dụng Lập trình Bất đồng bộ trong .NET Core — Siêu thị Mini Snack & Drink 24h**.

Nguyễn Mạnh Huy · MSSV 2124110339 · Lớp CCQ2411E · Lập trình Ứng dụng .NET Core (229162)

Các nhánh `Buoi01`, `Buoi02`, `Buoi03`, `Buoi04`, `Buoi05` lưu từng buổi thực hành. `Buoi05` kế thừa dữ liệu, phân quyền và bố cục WinForms của Buổi 4.

## Chạy bằng Visual Studio

1. Mở `Mini-SuperMarket-NguyenManhHuy.sln` trên Windows với .NET 9 SDK, Windows Forms, ASP.NET Core và SQL Server LocalDB. Chọn nhánh `Buoi05`.
2. Dừng bản đang chạy bằng **Shift + F5**. Nếu database đã cập nhật đến Buổi 4, chuyển sang bước 3. Khi cài mới hoặc còn thiếu migration, đặt `MiniSupermarket.API` làm Startup Project, mở **Tools → NuGet Package Manager → Package Manager Console**, chọn Default project là `MiniSupermarket.API` rồi chạy `Update-Database`. Buổi 4 có ba migration. `ShortenProductBarcodes` đổi mã mẫu thành `001`–`015`, `StorePosReceiptsAndBatchVersion` bổ sung hai cột và `CompleteSampleCustomerAddresses` cập nhật địa chỉ nhận hàng của khách mẫu còn dùng địa chỉ rút gọn. Chạy lại lệnh khi đã cập nhật sẽ không nạp trùng dữ liệu.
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

## Buổi 5 · Tiết 2 — Thử bốn API ADO.NET

Tiết 2 dùng chung `DefaultConnection` với Buổi 4. Tệp [AdoProductController.cs](MiniSupermarket.API/Controllers/AdoProductController.cs) truy vấn trực tiếp SQL Server qua `Microsoft.Data.SqlClient`. Tiết 1 nằm trong project Console riêng.

### Trên WinForms

- **Cashier hoặc Admin** mở **Bán hàng POS → Tra mã sản phẩm**. Khi mở tab hoặc bấm **Tải lại**, ứng dụng tải danh sách một lần. Gõ `khoai tay` hoặc `001` để lọc ngay trong bộ nhớ. Chọn **Thêm vào giỏ**, sau đó nhập `1` ở giỏ hàng và nhấn **Enter**. Mỗi lần thêm đều tra lại giá và số lượng còn bán được. Nếu lô còn hạn và đủ hàng, hai lần nhập được gộp thành một dòng số lượng 2.
- **Warehouse hoặc Admin** mở **Sản phẩm → Kiểm tra tồn kho**. Nhập `50` rồi bấm **Xem kết quả** hoặc **Enter**. Bên trái liệt kê sản phẩm có tồn kho từ 0 đến 50, tính cả lô hết hạn. Bên phải đếm số mã sản phẩm từng nhóm trên toàn kho. Thử đổi ngưỡng về `0` để xem hàng đã hết. Số mã theo nhóm vẫn tính trên toàn bộ sản phẩm.

### Trên Swagger

Đăng nhập bằng `POST /api/auth/login`, dán giá trị `token` vào **Authorize** rồi mở nhóm **AdoProduct**. Dùng `admin01` để thử được cả bốn API.

| GET | Vai trò | Kết quả |
| --- | --- | --- |
| `/api/ado-products/barcode/893456789001` | Admin, Cashier | `SqlDataReader` đọc một sản phẩm. Với dữ liệu mẫu, nhận 200 và mã `001`. Thử `999999999999` để nhận 404, `1a` để nhận 400. |
| `/api/ado-products/disconnected-cache` | Admin, Cashier | `totalLoaded`, thời điểm `cachedAt` và danh sách `data`. Mỗi yêu cầu tải một bản mới. |
| `/api/ado-products/filter-stock?minStock=50` | Admin, Warehouse | Bài 2.1 dùng `SqlDataReader` với `StockQuantity <= @MinStock`. Ngưỡng mặc định là 50. Giá trị âm trả 400. |
| `/api/ado-products/count-by-category` | Admin, Warehouse | Bài 2.2 dùng `GROUP BY` và `DataTable`, trả `categoryId`, `categoryName`, `total` cho từng nhóm có sản phẩm. |

Trong **Development**, `appsettings.Development.json` ánh xạ riêng mã ví dụ `893456789001` sang `001` để thử đúng đường dẫn trong giáo trình. Dữ liệu gốc và ô nhập WinForms vẫn dùng mã ngắn. Các mã `1`, `01`, `001` cùng trả về sản phẩm `001`.

Hai API đầu trả tồn kho thực tế cho Admin theo mặc định. WinForms gửi `forPos=true` để chỉ cộng lô đã sản xuất và chưa hết hạn. API luôn áp dụng quy tắc này cho Cashier, kể cả khi truyền `forPos=false`. Sản phẩm chờ giá bị chặn khi thêm vào giỏ. Chưa đăng nhập nhận 401, sai vai trò nhận 403.

Khi đọc bằng `SqlDataReader`, kết nối mở trong lúc duyệt các dòng. Với `SqlDataAdapter.Fill(table)`, kết nối ban đầu đang đóng nên adapter tự mở, nạp dữ liệu vào RAM rồi đóng lại. Controller giải phóng kết nối trước khi duyệt `DataTable`. Việc lọc danh sách đã tải tại POS không cần gọi API, còn thao tác thêm vào giỏ và thanh toán vẫn cần kết nối.

### Kiểm tra tự động

Giữ API chạy bằng profile **https** trong Development. Từ thư mục solution, chạy lệnh sau với bộ tài khoản mẫu và sản phẩm `001`.

```powershell
.\tests\Test-Buoi05-Tiet2.ps1
```

Script so sánh kết quả ADO.NET với dữ liệu kho và POS hiện có, kiểm tra phân quyền, mã lỗi, ngưỡng lọc và tổng theo nhóm. Cuối cùng script đo 20 lượt tra mã sau khi API đã chạy ổn định. Thời gian gồm cả yêu cầu HTTPS trên localhost và đọc JSON. Script không thanh toán hay sửa dữ liệu kinh doanh.

## Tài khoản thực hành và phân quyền

Mật khẩu ban đầu của cả 15 tài khoản là `123456`. Chỉ dùng bộ tài khoản này trong môi trường thực hành **Development**. Dùng `admin01` và `cashier01` thay cho các tên đăng nhập cũ của Buổi 3.

| Vai trò | Tài khoản | Màn hình khi đăng nhập | Menu được mở |
| --- | --- | --- | --- |
| Admin (4) | `admin01`, `admin02`, `admin_backup`, `supervisor` | Danh mục | POS, Danh mục, Sản phẩm, Khách hàng, Báo cáo, Tài khoản |
| Cashier (6) | `cashier01` đến `cashier06` | Bán hàng POS | POS, Khách hàng |
| Warehouse (5) | `ware01` đến `ware05` | Sản phẩm | Danh mục, Sản phẩm |

| Nghiệp vụ | Admin | Cashier | Warehouse |
| --- | --- | --- | --- |
| Xem, tìm, thêm và sửa danh mục, thương hiệu, sản phẩm và lô hàng | Có | Không | Có |
| Đặt giá bán hoặc xóa danh mục, thương hiệu, sản phẩm, lô hàng | Có | Không | Không |
| Lọc tồn kho và đếm số mặt hàng theo nhóm | Có | Không | Có |
| Tra mã sản phẩm và thanh toán tại POS | Có | Có | Không |
| Xem lại hóa đơn tại POS | Tất cả | Hóa đơn của mình và 15 hóa đơn mẫu | Không |
| Tra cứu, thêm và sửa tên, số điện thoại, địa chỉ khách hàng | Có | Có | Không |
| Điều chỉnh điểm, hạng thẻ hoặc xóa khách hàng | Có | Không | Không |
| Báo cáo doanh thu và quản lý hóa đơn | Có | Không | Không |
| Tạo tài khoản, đặt lại mật khẩu, khóa và mở khóa | Có | Không | Không |

Khách hàng do thu ngân tạo bắt đầu với 0 điểm và hạng Chuẩn. Khi thu ngân sửa thông tin liên hệ, hệ thống giữ nguyên điểm và hạng. Thanh toán POS tự cộng điểm. Hóa đơn POS đã thanh toán được giữ nguyên để khớp với tồn kho và điểm đã cộng. Admin vẫn có thể thêm, sửa và xóa hóa đơn nhập thủ công.

Sản phẩm do thủ kho tạo có trạng thái **Chờ giá**. Admin vào **Sản phẩm → Sửa** để đặt giá trước khi bán. Cả hai vai trò nhập tồn qua **Sản phẩm → Lô hàng**. Cột tồn ở Sản phẩm tính cả lô hết hạn. POS chỉ bán từ lô đã sản xuất và còn hạn. Nếu lô đã thay đổi trong lúc sửa, bấm **Hủy → Tải lại** rồi chọn lại lô để lấy số lượng mới nhất.

## Kiến trúc WinForms

`FormLogin` gửi yêu cầu bất đồng bộ đến `POST /api/auth/login`. `ApiClientService` gửi JWT qua Bearer header, `SessionManager` giữ tên đăng nhập, họ tên và vai trò trong bộ nhớ. JWT có thời hạn 2 giờ. Khi đăng xuất, WinForms gọi `POST /api/auth/logout` để thu hồi phiên hiện tại, xóa thông tin phiên và Bearer header rồi mở lại màn hình đăng nhập. Các phiên khác của cùng tài khoản vẫn dùng được. API lưu phiên trong bộ nhớ nên khi khởi động lại API, mọi người cần đăng nhập lại.

`FormMainShell` có thanh bên `panelSidebar`, thanh tiêu đề và thông tin nhân viên `panelTopHeader` cùng vùng `panelMainContent`. Khi chuyển menu, chương trình đóng và giải phóng form trước, làm nổi bật nút đã chọn, cập nhật tiêu đề và nhúng form con bằng `TopLevel = false`, `FormBorderStyle.None`, `DockStyle.Fill`. Khi quay lại POS, chương trình khôi phục giỏ hàng, số điện thoại và tiền khách đưa, tra lại thành viên và tính lại tiền thừa. Đăng xuất sẽ xóa giỏ hàng.

| Form con | Chức năng |
| --- | --- |
| `FormPOS` | Nhập hoặc quét mã, gộp sản phẩm trùng, điều chỉnh số lượng, tra khách, tính tiền thừa, thanh toán F9 và hủy giỏ |
| `FormStockOverview` | Xem mặt hàng có tồn kho thấp và số mã sản phẩm theo nhóm |
| `FormCategoryManagement` | Quản lý và tìm kiếm danh mục |
| `FormProductManagement` | Tìm theo tên, mã vạch hoặc hãng, lọc nhóm, đặt giá với quyền Admin và xem tồn kho |
| `FormCustomerManagement` | Tìm theo tên hoặc điện thoại, quản lý thông tin và điểm thành viên |
| `FormQuickReport` | Xem số hóa đơn, doanh thu thực thu và mặt hàng bán chạy theo ngày |
| `FormUserManagement` | Quản lý tài khoản và chọn vai trò khi tạo |
| `StoreReports` và `RecordEditor` | Nhúng Thương hiệu, Lô hàng trong Sản phẩm và Hóa đơn trong Báo cáo. Bấm Thêm hoặc chọn dòng rồi bấm Sửa để nhập liệu ngay bên phải bảng |

`FormMainShell` ẩn các nút ngoài quyền và kiểm tra lại vai trò khi mở form. Riêng báo cáo còn kiểm tra quyền trước khi tải dữ liệu. API kiểm tra vai trò độc lập qua `[Authorize]`. Khóa hoặc đặt lại mật khẩu làm mất hiệu lực các JWT đã cấp cho tài khoản đó. Admin không thể tự khóa mình.

## Lưu dữ liệu với đúng 6 bảng nghiệp vụ

API dùng ADO.NET và EF Core 9 trên `(localdb)\MSSQLLocalDB`, database `NguyenManhHuyMiniSupermarketDb`, Windows Authentication. Chuỗi kết nối nằm trong `MiniSupermarket.API/appsettings.json`. Tiết 2 giữ nguyên 6 bảng nghiệp vụ của Buổi 4 và không thêm migration.

| Bảng | Dữ liệu |
| --- | --- |
| `Categories` | Nhóm hàng |
| `Products` | Sản phẩm, mã vạch, giá và tồn kho |
| `Customers` | Khách hàng, hạng thẻ và điểm |
| `Brands` | Thương hiệu |
| `ProductBatches` | Số lượng, hạn dùng và `RowVersion` để phát hiện thao tác sửa từ dữ liệu cũ |
| `Orders` | Hóa đơn, khách hàng, tổng tiền, giảm giá, thực thu, phương thức, trạng thái thanh toán và `ReceiptJson` cho chi tiết POS |

`__EFMigrationsHistory` là bảng kỹ thuật có sẵn của EF Core. Có thể kiểm tra trong SSMS bằng truy vấn sau.

```sql
USE NguyenManhHuyMiniSupermarketDb;
SELECT name FROM sys.tables WHERE name <> '__EFMigrationsHistory' ORDER BY name;
SELECT ProductName, Barcode, Price, StockQuantity FROM Products ORDER BY ProductId;
SELECT OrderNumber, OrderDate, FinalAmount, Status FROM Orders ORDER BY OrderId DESC;
```

Khi thanh toán POS, API ghi chi tiết gồm nhân viên, tiền nhận và các dòng sản phẩm vào `Orders.ReceiptJson` cùng giao dịch với hóa đơn, tồn kho và điểm thành viên. Báo cáo đọc trực tiếp từ SQL Server. Hóa đơn cũ chỉ có tổng tiền vẫn được tính vào doanh thu. Chỉ hóa đơn có chi tiết mới được tính khi tìm sản phẩm bán chạy.

Tài khoản vẫn nằm trong `%LOCALAPPDATA%\MiniSupermarket\Buoi04\accounts.json` của người chạy API. Mật khẩu được băm bằng ASP.NET Core Identity PasswordHasher. API tự khởi tạo 15 tài khoản khi sử dụng lần đầu trong Development. Có thể đổi thư mục qua cấu hình `StoreDataPath`. Nếu chuyển máy, sao lưu tệp này cùng database để giữ tài khoản đã thay đổi.

Nếu từng bán trên bản cũ có thư mục `receipts`, sau khi cập nhật database và dừng API, có thể chạy lệnh sau một lần để nhập chi tiết còn thiếu. Lệnh chỉ nhập tệp khớp hóa đơn POS đã có và giữ nguyên tệp gốc.

```powershell
dotnet run --project MiniSupermarket.API --launch-profile https -- --ImportLegacyReceipts=true
```

Địa chỉ nhận hàng của 15 khách mẫu sử dụng các địa điểm công cộng tại TP. Hồ Chí Minh, tham khảo [danh sách do Báo Điện tử Chính phủ công bố](https://tphcm.baochinhphu.vn/dia-chi-tru-so-168-phuong-xa-moi-o-tphcm-tu-ngay-1-7-101250626094828113.htm). Đây là dữ liệu minh họa, không xác định nơi cư trú của cá nhân.

## Kiểm thử trong lớp

### Tra mã và xem hóa đơn trên WinForms

1. Đăng nhập `cashier01`, mở **Bán hàng POS → Tra mã sản phẩm**. Tìm theo tên (có thể gõ `khoai tay`) hoặc mã như `001`. Chọn món rồi nhấn **Enter**, nhấp đúp hoặc bấm **Thêm vào giỏ**. Giỏ hiển thị mã vạch đủ 3 chữ số. Món chưa có giá hoặc hết hàng còn hạn không thể thêm.
2. Trong **Giỏ hàng**, nhập tiền khách đưa. Chuyển qua **Xem lại hóa đơn** rồi quay về **Giỏ hàng** để kiểm tra tiền và sản phẩm vẫn còn.
3. Tìm hóa đơn theo mã, ngày hoặc tên món. Chọn một dòng để xem chi tiết nếu đã lưu. Các hóa đơn mẫu ngày 11/12/2026 chỉ có tổng tiền. Sau khi bán, kiểm tra hóa đơn POS bằng tài khoản đã bán, sau đó đăng nhập thu ngân khác để kiểm tra hóa đơn được ẩn.
4. WinForms lấy danh sách qua `GET /api/ado-products/disconnected-cache?forPos=true`. API cũ `GET /api/pos/products` vẫn dùng được để đối chiếu. `GET /api/pos/receipts` lọc theo người đăng nhập. Các API này chỉ đọc, dành cho Admin và Cashier. Chức năng quản lý hóa đơn và báo cáo vẫn dành riêng cho Admin.

### Bán hàng và xem báo cáo

Mã vạch được lưu với 3 chữ số. Tại POS hoặc khi thêm, sửa sản phẩm, có thể nhập `1` thay cho `001` hoặc `16` thay cho `016`. Các mã trùng sau khi thêm số 0 ở đầu sẽ bị từ chối khi tạo sản phẩm.

1. Đăng nhập `cashier01`. Nhập `001`, nhấn **Enter**, sau đó nhập `1` và nhấn **Enter** lần nữa. Với bộ mẫu gốc và lô còn hạn, giỏ có một dòng khoai tây lát phô mai, số lượng 2, tổng 30.000 đồng.
2. Nhập `0901122334` rồi bấm **Tra cứu**, hoặc để trống nếu là khách lẻ. Nhập `50000` ở ô tiền khách đưa. Tiền thừa phải là 20.000 đồng. Chuyển sang **Khách hàng** rồi quay lại **Bán hàng POS** để kiểm tra giỏ hàng, thông tin thành viên và tiền thừa.
3. Nhấn **F9** hoặc **Thanh toán** để ghi giao dịch thật. API kiểm tra giá, số lượng, lô còn hạn và số tiền nhận. Hệ thống ưu tiên lô hết hạn sớm, ghi hóa đơn, trừ tồn kho và cộng 1 điểm cho mỗi 10.000 đồng trọn vẹn khi khách có thẻ. Các cập nhật SQL chạy trong cùng giao dịch.
4. Đăng xuất, đăng nhập `admin01`, mở **Báo cáo → Tổng quan** và chọn ngày bán. So với trước khi bán, số hóa đơn tăng 1, doanh thu tăng 30.000 đồng. Mở **Hóa đơn** để tìm mã vừa ghi. Ngày 11/12/2026 của bộ mẫu ban đầu có 15 hóa đơn với tổng thực thu 561.000 đồng.
5. Đăng nhập `ware01`, xem số lượng tại **Sản phẩm** và **Lô hàng**. Cả hai giảm 2. Lô hết hạn có nền đỏ nhạt và trạng thái **Hết hạn**. Kiểm tra không có nút POS, Khách hàng, Tài khoản hay Báo cáo.
6. Thử giỏ trống, thiếu tiền, số điện thoại không tồn tại và số lượng lớn hơn tồn kho. Các lần thanh toán không hợp lệ không được tạo hóa đơn.

### Tài khoản và phân quyền

1. Đăng nhập `admin01` và mở **Tài khoản**. Tạo thử một Cashier, chọn dòng mới và bấm **Khóa tài khoản**. Đăng xuất rồi kiểm tra tài khoản đó không đăng nhập được.
2. Dùng Admin mở khóa tài khoản, nhập mật khẩu mới vào ô **Mật khẩu mới**, chọn dòng và bấm **Đặt lại mật khẩu**. Kiểm tra mật khẩu cũ bị từ chối.
3. Trong Swagger, gọi `POST /api/auth/login`, sao chép giá trị `token` vào **Authorize**. Kiểm tra `GET /api/reports/daily?date=2026-12-11` trả 200 với Admin, 403 với Cashier và Warehouse, 401 nếu chưa đăng nhập.
4. Dùng `cashier01` mở **Khách hàng**. Ô điểm chỉ cho đọc, hạng thẻ bị khóa và nút Xóa bị ẩn. Dùng `ware01` mở **Sản phẩm → Sửa** để kiểm tra giá và tồn chỉ cho đọc. Kiểm tra các màn hình kho đều ẩn nút Xóa.
5. Trong Swagger, dùng token đã đăng nhập để gọi `POST /api/auth/logout` rồi dùng lại chính token đó. API phải trả 401 khi truy cập chức năng yêu cầu đăng nhập.
6. Để tự động kiểm tra quyền, mã vạch, tồn kho và đăng xuất, giữ API đang chạy và mở PowerShell tại thư mục solution. Script dùng ba tài khoản mẫu với mật khẩu ban đầu và không ghi dữ liệu kinh doanh.

```powershell
.\tests\Test-Buoi04.ps1
```
