# Thực hành lập trình web: Lab 4, Lab 5 và Lab 6

Mỗi thư mục là **một ứng dụng ASP.NET Core MVC .NET 6 độc lập**, tiếp nối giao diện sản phẩm đã làm ở `ThucHanh_10/Lab2`. Có thể mở cả ba bằng `ThucHanh_11.sln`, chọn một project làm **Set as Startup Project** rồi F5.

| Thư mục | Nội dung chính | Dữ liệu |
| --- | --- | --- |
| `Lab4` | Identity (đăng ký, đăng nhập, đăng xuất; họ, tên, tuổi, địa chỉ), SQL Server + EF Core, Area Admin quản lý sản phẩm/danh mục/đơn hàng và xem người dùng, giao diện cửa hàng | `ThucHanh11_Lab4` |
| `Lab5` | Toàn bộ Lab 4, cộng giỏ hàng trong session, cập nhật số lượng, xóa khỏi giỏ, đặt hàng, xem đơn hàng của chính mình | `ThucHanh11_Lab5` |
| `Lab6` | Toàn bộ Lab 5, cộng API REST sản phẩm, Swagger ở môi trường Development, giao diện `fetch` đọc/thêm/sửa/xóa qua API | `ThucHanh11_Lab6` |

## Chạy ứng dụng

1. Dùng **Visual Studio 2022** có workload **ASP.NET and web development**, .NET 6 SDK, và **SQL Server Express LocalDB**. Mở `ThucHanh_11.sln`, chọn một project rồi F5. Hoặc vào thư mục lab và chạy `dotnet restore`, `dotnet run`.
2. Mỗi lab tự tạo database riêng, bảng Identity/sản phẩm/danh mục/đơn hàng và dữ liệu mẫu trong lần chạy đầu bằng `Database.EnsureCreatedAsync()`. Không cần chạy script SQL. Nếu máy dùng SQL Server instance khác, sửa `ConnectionStrings:DefaultConnection` trong `appsettings.json` của lab tương ứng.
3. Để dùng trang Admin, đặt **hai biến môi trường** `LAB_ADMIN_EMAIL` và `LAB_ADMIN_PASSWORD` trước lần chạy. Mật khẩu cần ít nhất 8 ký tự, chữ hoa, chữ thường, số và ký tự đặc biệt theo Identity. Ví dụ trong PowerShell trước `dotnet run`:

   ```powershell
   $env:LAB_ADMIN_EMAIL = 'admin@example.com'
   $env:LAB_ADMIN_PASSWORD = 'YourStrongPassword123!'
   dotnet run --project Lab4/Lab4.csproj
   ```

   Thay ví dụ bằng mật khẩu riêng. Nếu chạy từ Visual Studio, khai báo biến môi trường trong **Project Properties → Debug → Environment variables** (hoặc khởi động Visual Studio từ PowerShell đã đặt biến). Khi tạo thành công, đăng nhập rồi mở `/Admin`. Việc đăng ký từ website chỉ tạo tài khoản `Customer`, không cấp vai trò Admin. Có thể dùng cùng email/mật khẩu để seed Admin ở cả ba lab vì chúng dùng database riêng.

> Mỗi database được tạo bởi `EnsureCreated`, phục vụ môi trường lab. Khi muốn chuyển sang EF Core Migrations trong dự án khác, nên tạo database mới cùng migration khởi đầu; không chạy `dotnet ef database update` trên database đã tạo bằng `EnsureCreated`.

## Bài tập và đường dẫn

### Lab 4

- `/Account/Register`, `/Account/Login`: trang đăng ký, đăng nhập dùng Identity; có thông tin bổ sung và giao diện thống nhất với cửa hàng.
- `/Admin`, `/Admin/Product`, `/Admin/Category`, `/Admin/Order`, `/Admin/User`: chỉ tài khoản vai trò Admin truy cập được. Admin có thể thêm/sửa/xóa sản phẩm, danh mục; xem đơn, thay đổi trạng thái đơn và xem người dùng.
- Trang sản phẩm công khai `/Product/Index` và `/Product/Display/{id}`. Ảnh tải lên nằm trong `wwwroot/images/uploads`, cho phép JPG/PNG/WebP tối đa 5 MB/ảnh và 6 ảnh bổ sung mỗi sản phẩm. Ảnh SVG đi kèm là dữ liệu mẫu.

### Lab 5

- Mở một trang `/Product/Display/{id}`, nhập số lượng rồi bấm **Thêm vào giỏ hàng**. `/ShoppingCart/Index` cập nhật số lượng hoặc bỏ sản phẩm; giỏ hàng được lưu bằng session trong 30 phút.
- `/ShoppingCart/Checkout` yêu cầu đăng nhập và nhập địa chỉ giao hàng. Sau khi lưu đơn vào SQL Server, trang xác nhận hiển thị mã đơn; `/Order/Index` và `/Order/Display/{id}` chỉ hiển thị đơn của người đang đăng nhập. Giá và tên sản phẩm được lấy lại từ DB khi đặt hàng.

### Lab 6

- Trang chủ dẫn tới `/ApiProducts/Index`, tải danh sách bằng `fetch('/api/products')`; trang chi tiết, tạo, sửa, xóa đều lấy/gửi dữ liệu qua API. Trang chỉnh sửa/xóa chỉ cho Admin; token chống giả mạo được gửi bằng header từ trang quản trị.
- `GET /api/products` → 200; `GET /api/products/{id}` → 200 hoặc 404; `POST /api/products` → 201; `PUT /api/products/{id}` → 204; `DELETE /api/products/{id}` → 204 hoặc 404. POST/PUT/DELETE yêu cầu cookie đăng nhập Admin và anti-forgery token; sử dụng các trang giao diện để thử thuận tiện.
- `/swagger` trong môi trường `Development` mô tả endpoint; GET có thể thử trực tiếp. Để gọi các thao tác ghi bằng Postman, cần dùng cookie đăng nhập Admin **và** header `RequestVerificationToken` tương ứng. Giao diện trong project tự gửi đủ hai giá trị này.

## Kiểm thử gợi ý

- Lab 4: đăng ký khách, đăng xuất, đăng nhập; xác nhận khách không vào `/Admin`; đăng nhập Admin, thêm/sửa/xóa sản phẩm và danh mục; tải ảnh thật và xem trang chi tiết.
- Lab 5: thêm cùng sản phẩm hai lần, đổi số lượng, bỏ một sản phẩm, đăng nhập đặt đơn, xem lại bằng đúng tài khoản, thử mở đơn từ tài khoản khác để nhận 404.
- Lab 6: mở `/api/products`, thử ID không có để nhận 404; đăng nhập Admin rồi thao tác qua các trang `/ApiProducts/Create`, `/ApiProducts/Edit/{id}`, `/ApiProducts/Delete/{id}`, kiểm tra danh sách cập nhật và Swagger.

Mã nguồn C# và JavaScript đã được kiểm tra cú pháp; logic cộng/trừ giỏ được chạy thử riêng. Môi trường tạo bài không có .NET SDK/SQL Server nên **chưa xác nhận biên dịch Razor hay chạy ứng dụng với SQL Server**. Các bước chạy trên Windows ở trên dùng để xác nhận đầy đủ trước khi nộp.
