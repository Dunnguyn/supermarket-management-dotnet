# Backend Supermarket Management

## Tạo database

1. Mở SSMS và kết nối tới SQL Server instance đang chạy.
2. Chạy `database/01_schema.sql`, rồi `database/02_seed.sql` trong SSMS.
3. Tạo hash admin bằng PowerShell:

   ```powershell
   cd "D:\study\lập trình Net\bài tập lớn\be"
   .\tools\GeneratePasswordHash.ps1
   ```

   Nhập mật khẩu ít nhất 10 ký tự. Mở `SQLQuery1.sql`, thay `REPLACE_WITH_GENERATED_PBKDF2_HASH` bằng hash script vừa in (không thêm `< >`), rồi chạy SQLQuery1 trong SSMS. User tạo là `admin`; password là mật khẩu đã nhập. Không có mật khẩu mặc định. Đặt lại password tương tự bằng `SQLQuery3.sql`.

Nếu database đã có dữ liệu, backup trước. Script schema bỏ qua bảng đã tồn tại; nó không migrate các cột cũ.

## Connection string và JWT

Sửa `src/Supermarket.Api/Web.config`. SQL Server mặc định trên cùng máy:

```xml
connectionString="Data Source=.;Initial Catalog=SupermarketManagement;Integrated Security=True;MultipleActiveResultSets=False;TrustServerCertificate=True"
```

SQL Express thường là:

```xml
connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=SupermarketManagement;Integrated Security=True;MultipleActiveResultSets=False;TrustServerCertificate=True"
```

SQL Login dùng `Data Source=TEN_MAY\INSTANCE;Initial Catalog=SupermarketManagement;User ID=LOGIN;Password=MAT_KHAU;TrustServerCertificate=True`. Tài khoản cần quyền đọc/ghi database. Không đưa connection string SQL vào frontend hoặc Git. Với Integrated Security, cấp quyền DB cho Windows user chạy IIS Express.

Thay `JwtSecret` trong appSettings bằng chuỗi ngẫu nhiên riêng tối thiểu 32 byte UTF-8. Ví dụ tạo secret:

```powershell
$bytes = New-Object byte[] 48
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
[Convert]::ToBase64String($bytes)
```

Không dùng `CHANGE_THIS...`; API từ chối ký/xác thực token với placeholder hoặc secret ngắn. Không commit `Web.config` sau khi điền bí mật.

## Build, chạy, test

1. Mở `SupermarketManagement.sln` bằng Visual Studio 2022+ và restore NuGet.
2. Đảm bảo SQL Server chạy; DB đã tạo; cập nhật connection string và `JwtSecret`.
3. Đặt `Supermarket.Api` làm Startup Project, chọn IIS Express, nhấn F5. Swagger: `https://localhost:44341/swagger`.
4. Kiểm tra DB: `GET https://localhost:44341/api/health` trả `status: ok` và `database: connected`.
5. Trong Swagger gọi `POST /api/auth/login`:

   ```json
   { "username": "admin", "password": "MAT_KHAU_ADMIN_CUA_BAN" }
   ```

   Copy `accessToken`, nhấn **Authorize**, nhập `Bearer <accessToken>`.

PowerShell login và test dashboard:

```powershell
$base = 'https://localhost:44341'
$login = Invoke-RestMethod "$base/api/auth/login" -Method Post -ContentType 'application/json' -Body (@{ username='admin'; password='MAT_KHAU_ADMIN_CUA_BAN' } | ConvertTo-Json)
$headers = @{ Authorization = "Bearer $($login.accessToken)" }
Invoke-RestMethod "$base/api/dashboard" -Headers $headers
```

Luồng thử nghiệp vụ: `GET /api/categories`, `/api/brands`, `/api/units`; tạo sản phẩm qua `POST /api/products`; nhập tồn thử bằng `POST /api/inventory/adjustments` với `type=INCREASE`; bán bằng `POST /api/sales/checkout`; đối chiếu `GET /api/inventory`, `/api/sales`, `/api/sales/{id}/invoice`, `/api/dashboard` và `/api/reports/revenue`. Dùng dữ liệu thử vì checkout/void/return ghi giao dịch và ledger thật vào DB.

Project là ASP.NET Web API 2/.NET Framework 4.8 kiểu IIS; không chạy bằng `dotnet run`.

## Kết nối với frontend

Gửi frontend **chỉ API Base URL**, không gửi thông tin SQL:

```text
API Base URL: https://localhost:44341/api
Swagger:      https://localhost:44341/swagger
Đăng nhập:    POST /auth/login; dùng Authorization: Bearer <accessToken>
```

WinForms dùng `HttpClient` gọi REST API. Ví dụ:

```csharp
var client = new HttpClient { BaseAddress = new Uri("https://localhost:44341/api/") };
var json = JsonConvert.SerializeObject(new { username = "admin", password = password });
var response = await client.PostAsync("auth/login", new StringContent(json, Encoding.UTF8, "application/json"));
response.EnsureSuccessStatusCode();
var login = JsonConvert.DeserializeObject<LoginResponse>(await response.Content.ReadAsStringAsync());
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
```

Giữ token trong memory, refresh bằng `/auth/refresh`, logout bằng `/auth/logout`; không ghi credential vào source. FE ở máy khác phải dùng hostname/IP máy chạy API thay cho `localhost`; cần IIS/HTTPS/firewall cho phép. FE tuyệt đối không kết nối thẳng SQL. CORS hiện cho phép `http://localhost:5173` (React dev); ứng dụng WinForms gọi HTTP trực tiếp nên không cần CORS.

## Endpoint

| Phân hệ | API |
|---|---|
| Health/Auth | `GET /api/health`; `POST /api/auth/login`, `/refresh`, `/logout` |
| Lookup | `GET /api/roles` (Admin), `/api/brands`, `/api/units` |
| User/catalog | CRUD `/api/users` theo method hỗ trợ; CRUD `/api/categories`, `/api/products` (search tên/SKU/barcode, paging) |
| Supplier/stock | `/api/suppliers`, `/api/inventory`, `/api/inventory/low-stock`, `/api/inventory/adjustments` |
| Purchase | `GET/POST /api/purchase-orders`, `POST /api/purchase-orders/{id}/receive` |
| Customer/promotion | `/api/customers`, `/api/customers/{id}/loyalty`, `/api/promotions` |
| POS/sales | `POST /api/sales/checkout`; `GET /api/sales`, `/api/sales/{id}`, `/api/sales/{id}/invoice`; `POST /api/sales/{id}/void`, `/returns` |
| Dashboard/report | `/api/dashboard`, `/api/reports/revenue`, `/api/reports/inventory`, `/api/reports/sales-by-cashier` |
| Notification | `GET /api/notifications`; `PUT /api/notifications/{id}/read`, `/api/notifications/read-all` |

Dashboard trả doanh thu/đơn trong ngày, số sản phẩm còn hàng, low/out-of-stock, doanh số 7 ngày, doanh thu theo danh mục, top 10, và danh sách tồn thấp. Ngày tính theo lịch Việt Nam; timestamps trong DB lưu UTC. Các controller và query cung cấp JSON cho WinForms DataGridView/Chart.

## Đối chiếu đầu việc Dev BE trong Excel

| Công việc | Tình trạng thực tế |
|---|---|
| Solution Web API 2, .NET 4.8, Swagger | Có; build thành công. Chưa deploy IIS. |
| ERD, DDL, seed | SQL Server schema/seed có trong `database`; dựa trên ERD và bổ sung luồng PO/customer/promotion/return. Chưa kiểm tra trên SQL Server thật ở máy hiện tại. |
| API contract/JWT/Auth/RBAC | Có Swagger, login/refresh/logout, PBKDF2, role authorization; phải cấu hình secret và tạo admin. Chưa kiểm thử security độc lập. |
| CRUD category/product, barcode, search, page | API có; FE chưa gọi API. |
| Supplier/PO/nhập kho transaction | API có; receive cập nhật Inventory và StockMovement trong transaction. Chưa có endpoint hủy PO. |
| Customer/promotion/POS/checkout | API có transaction, trừ kho, thanh toán, hóa đơn, tích/đổi điểm. Nhóm cần chốt thuế/điểm. |
| Locking/lịch sử/return/invoice | Có locking, sales history, invoice JSON, return/void. Return chưa hoàn qua cổng thanh toán; partial return chưa reverse points. |
| Tối ưu kho/report/dashboard | Query/index cơ bản có; chưa benchmark hay concurrency stress test. Dashboard query khớp thẻ/biểu đồ/bảng trên form. |
| API integration với FE | Chưa hoàn tất: WinForms forms hiện không có HTTP/API call; cần frontend nối HttpClient và bind response vào controls. |
| IIS deploy/backup/handover | Chưa publish, chưa tạo backup DB thật. Tài liệu setup/test/connection có trong guide này. |

Form Notifications có API đọc/đánh dấu đã đọc, nhưng backend chưa tự phát sinh thông báo khi bán hàng hay tồn kho thay đổi. Muốn trang này có dữ liệu cần thêm quy tắc tạo notification.

Repo frontend hiện có là WinForms .NET Framework 4.7.2, trong khi Excel mô tả React/Vite. Backend hỗ trợ REST API cho cả client, nhưng nhóm cần thống nhất client thực tế. PDFs môn học tập trung vào C#, OOP, controls/WinForms và ADO.NET/SQL Server; code dùng các khái niệm đó. Chưa có layout Crystal Reports được cung cấp nên hóa đơn trả dữ liệu JSON.

**Kiểm chứng hiện tại:** MSBuild Debug thành công. SQL Server tại `.` không phản hồi trên máy này, nên chưa chạy test end-to-end với database.
