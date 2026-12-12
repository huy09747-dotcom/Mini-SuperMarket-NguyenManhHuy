# Siêu thị Mini Snack & Drink 24h

**Đề tài:** Thiết kế Hệ thống Quản lý Bán lẻ ứng dụng Lập trình Bất đồng bộ trong .NET Core -- Siêu thị Mini Snack & Drink 24h.

Nhân viên dùng WinForms để quản lý nhóm đồ ăn vặt, nước uống và khách hàng thành viên. Các thao tác đăng nhập, tải, tìm kiếm và cập nhật dữ liệu gọi Web API qua HTTP bằng async/await để giao diện có thể tiếp tục xử lý trong lúc chờ phản hồi.

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 9.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 9.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 9.0)
* **Backend:** ASP.NET Core Web API, EF Core 9, SQL Server LocalDB, LINQ
* **Frontend:** Windows Forms App (.NET 9.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│
└── README.md                           # Tài liệu mô tả dự án
```

## 4. Hướng dẫn Chạy và Kiểm thử Dự án

### Cách chạy đồng thời cả 2 Project trên Visual Studio

1. Mở tệp .sln bằng **Visual Studio**.
2. Nhấp chuột phải vào tên **Solution** (trên cùng)  chọn **Properties**.
3. Chọn mục **Startup Project**  tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   - MiniSupermarket.API  **Start**
   - MiniSupermarket.WinForms  **Start**
5. Nhấn **Apply**  **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

**Lưu ý:** Đảm bảo số cổng (Port) trong BaseAddress (ví dụ: [https://localhost:7213/api/](https://localhost:7213/api/)) tại ApiClientService.cs trùng khớp với cổng HTTPS đang chạy của MiniSupermarket.API.

## Buổi 2 – Xác thực JWT và phân quyền

Chạy API với profile **https** và môi trường **Development**. Khi chạy đồng thời hai project, WinForms mở FormLogin. AuthController cấp token HS256 có thời hạn 2 giờ. SessionManager lưu token và vai trò trong bộ nhớ; ApiClientService gửi Bearer token cho các thao tác danh mục và khách hàng. Trong Development, API sinh khóa ký mới mỗi lần chạy nếu chưa cấu hình JwtSettings:Secret, nên cần đăng nhập lại sau khi khởi động lại API.

### Thử trên Swagger

Mở https://localhost:7213/swagger. Gọi POST /api/auth/login với username và password. Hai tài khoản mẫu là admin và cashier, cùng mật khẩu 123456. Bấm **Authorize**, dán riêng giá trị token. Khi đổi vai trò hãy bấm **Logout** trong hộp Authorize rồi nhập token mới.

| Thao tác | Kết quả |
| --- | --- |
| Chưa đăng nhập, GET /api/categories hoặc /api/customers | 401 |
| Đăng nhập sai mật khẩu | 401 |
| Cashier gọi GET /api/categories/staff-pos | 200 |
| Cashier gọi GET /api/categories/admin-dashboard | 403 |
| Admin gọi GET /api/categories/admin-dashboard | 200 |
| Cashier gửi POST /api/customers có số điện thoại 12345 hoặc điểm âm | 400 |
| Cashier thêm khách hợp lệ rồi gọi DELETE /api/customers/{id} với ID vừa tạo | 201 khi thêm, 403 khi xóa |
| Admin xóa cùng ID | 204 |

Dữ liệu mẫu để thêm khách thử nghiệm:

```json
{ "customerName": "Khách Hàng Tiềm Năng", "phoneNumber": "0901234567", "rewardPoints": 10 }
```

### Thử trên WinForms

Đăng nhập cashier, thử tải, tìm, thêm danh mục và kiểm tra nút sửa, xóa bị khóa rồi mở màn hình khách hàng. Kiểm tra tiêu đề ghi Cashier, danh sách tải được, thêm/sửa/tìm hoạt động và nút Xóa bị khóa. Chọn **Đăng xuất**, đăng nhập admin, chọn khách vừa thêm rồi xóa. Từ Buổi 3, nhóm hàng và khách hàng được lưu trong SQL Server.

## Buổi 3 – SQL Server và EF Core Code-First

API dùng Windows Authentication với instance SQL Server **(localdb)\MSSQLLocalDB**, database **NguyenManhHuyMiniSupermarketDb**. Có thể đổi DefaultConnection trong appsettings.json khi chạy trên máy khác.

1. Trong Visual Studio, chọn MiniSupermarket.API làm Startup Project. Mở Tools → NuGet Package Manager → Package Manager Console và chọn Default project là MiniSupermarket.API.
2. Chạy **Update-Database**. Năm migration đã có trong thư mục Migrations. InitialCreateDatabase tạo Categories, Products và 5 nhóm hàng Snack & Drink. AddCustomersTable tạo Customers với 3 khách mẫu và chỉ mục duy nhất cho số điện thoại. AddSnackDrinkCategories thêm 15 nhóm hàng, nâng tổng số nhóm mẫu lên 20. SeedSnackDrinkProducts loại 5 nhóm mẫu trống và nạp 15 sản phẩm vào 15 nhóm tương ứng. AddBrandsBatchesOrders bổ sung 15 thương hiệu, 15 lô hàng và 15 hóa đơn, đồng thời bổ sung khách hàng đến 15 dòng. Tên thương hiệu, liên hệ, giá, tồn kho và hóa đơn là dữ liệu mô phỏng.
3. Chạy API với profile https và khởi động WinForms. Chọn **Sản phẩm** trên màn hình nhóm hàng để xem sản phẩm, lọc theo nhóm và tải lại dữ liệu. Admin và Cashier đều xem được qua GET /api/products. Đăng nhập bằng admin, thêm một nhóm hàng và một khách có số điện thoại mới. Tìm lại từng dòng rồi sửa mô tả nhóm hàng và điểm tích lũy của khách.
4. Tắt cả API và WinForms, mở lại và đăng nhập. Kiểm tra các giá trị vừa sửa, sau đó thử xóa bản ghi thử nghiệm. Cashier được xem, tìm, thêm nhóm hàng và thêm/sửa khách. Chỉ Admin được sửa, xóa nhóm hàng, sửa, xóa sản phẩm và xóa khách hàng.
5. Trong SSMS, kết nối cùng instance với Windows Authentication và chạy các truy vấn dưới đây để đối chiếu dữ liệu đã ghi từ Swagger hoặc WinForms.

```sql
USE NguyenManhHuyMiniSupermarketDb;
SELECT MigrationId FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;
SELECT CategoryId, CategoryName, Description FROM dbo.Categories ORDER BY CategoryId;
SELECT CustomerId, CustomerName, PhoneNumber, RewardPoints FROM dbo.Customers ORDER BY CustomerId;
SELECT p.ProductName, b.BrandName, l.BatchCode, l.Quantity, l.ImportPrice, l.ExpiryDate
FROM dbo.Products p
JOIN dbo.Brands b ON b.BrandId = p.BrandId
JOIN dbo.ProductBatches l ON l.ProductId = p.ProductId;
SELECT o.OrderNumber, o.OrderDate, c.CustomerName, o.TotalAmount, o.Discount, o.FinalAmount, o.PaymentMethod
FROM dbo.Orders o LEFT JOIN dbo.Customers c ON c.CustomerId = o.CustomerId
ORDER BY o.OrderDate;
```

SupermarketDbContext ánh xạ sáu bảng nghiệp vụ. Mỗi sản phẩm thuộc một nhóm hàng và có thể có nhiều lô. Số lượng trong lô mẫu lấy từ tồn kho lúc tạo dữ liệu. Khi xóa sản phẩm, các lô liên quan cũng bị xóa. Khi xóa khách hàng, hóa đơn được giữ lại với CustomerId trống. SQL Server tính FinalAmount bằng TotalAmount trừ Discount. Các API danh mục và khách hàng truy vấn và lưu bất đồng bộ. API hỗ trợ PUT và DELETE /api/products/{id} cho Admin.

### Quản lý dữ liệu và đổi tài khoản

Admin có thể tải lại, lọc, thêm, sửa và xóa trên cả sáu màn hình. Cashier có thể tải lại, lọc và thêm trên cả sáu màn hình, chỉ được sửa khách hàng và bị khóa quyền xóa. API kiểm tra vai trò khi nhận yêu cầu.

Trong Sản phẩm, Thương hiệu, Lô hàng và Hóa đơn, bấm **Thêm** để nhập dữ liệu hoặc chọn một dòng rồi bấm **Sửa** hay **Xóa**. Nhấn **Lưu** để ghi dữ liệu. Thêm lô sẽ cộng số lượng vào tồn kho, sửa lô điều chỉnh phần chênh lệch và xóa lô trừ số lượng của lô. Nếu nhập tồn kho bằng lô, đặt tồn ban đầu của sản phẩm mới bằng 0 để tránh tính hai lần.

Từ màn hình nhóm hàng, Admin và Cashier có thể chọn **Thương hiệu** để xem số sản phẩm theo hãng, **Lô hàng** để xem hạn sử dụng và giá nhập, hoặc **Hóa đơn** để xem khách hàng và số tiền đã thanh toán. Gõ vào ô tìm kiếm để lọc danh sách, xóa từ khóa để hiện tất cả hoặc bấm **Tải lại** để đọc dữ liệu mới từ API.

Đóng cửa sổ tra cứu rồi chọn **Đăng xuất** ở màn hình nhóm hàng để xóa phiên đăng nhập trên máy và đổi tài khoản. Đóng cửa sổ chính bằng nút X để thoát ứng dụng.

## 👨‍💻 5. Tác giả

- **Họ tên sinh viên:** Nguyễn Mạnh Huy
- **Mã sinh viên:** 2124110339
- **Lớp học phần:** CCQ2411E
