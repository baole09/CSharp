# C# và .NET — Thực hành lập trình

[![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows](https://img.shields.io/badge/Windows-0078D4?style=flat-square&logo=windows&logoColor=white)](https://www.microsoft.com/windows)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)

Repository tổng hợp các bài thực hành C#/.NET theo từng tuần, từ lập trình hướng đối tượng đến Windows Forms, truy cập dữ liệu, web MVC và REST API.

## Nội dung

- [Công nghệ](#công-nghệ)
- [Lộ trình thực hành](#lộ-trình-thực-hành)
- [Nhật ký học tập](#nhật-ký-học-tập)
- [Môi trường chạy](#môi-trường-chạy)
- [Chạy project](#chạy-project)
- [Cấu trúc repository](#cấu-trúc-repository)
- [Cơ sở dữ liệu](#cơ-sở-dữ-liệu)
- [Thông tin sinh viên](#thông-tin-sinh-vien)
- [Đóng góp](#đóng-góp)

## Công nghệ

| Nhóm | Công nghệ |
| --- | --- |
| Ngôn ngữ và nền tảng | C#, .NET, .NET Framework |
| Ứng dụng desktop | Console, Windows Forms |
| Truy vấn và dữ liệu | LINQ, ADO.NET, LINQ to SQL, Entity Framework 6, EF Core |
| Cơ sở dữ liệu | SQL Server, SQL Server Express LocalDB |
| Web | ASP.NET Core MVC, ASP.NET Core Identity, Razor, REST API, Swagger |
| Công cụ | Visual Studio 2022, .NET SDK, SQL Server Management Studio |

## Lộ trình thực hành

| Tuần | Chủ đề | Thư mục |
| ---: | --- | --- |
| 02 | C# cơ bản và lập trình hướng đối tượng | [Tuan02](./Tuan02/) |
| 03 | LINQ | [Tuan03](./Tuan03/) |
| 04 | Windows Forms cơ bản | [Tuan04](./Tuan04/) |
| 05 | Windows Forms nâng cao | [Tuan05](./Tuan05/) |
| 06 | ADO.NET và SQL Server | [Tuan06](./Tuan06/) |
| 07 | DataSet, DataAdapter và báo cáo | [Tuan07](./Tuan07/) |
| 08 | LINQ to SQL và Entity Framework | [Tuan08](./Tuan08/) |
| 09 | ASP.NET Core MVC | [Tuan09](./Tuan09/) |
| 10 | ASP.NET Core Identity, EF Core, giỏ hàng và REST API | [Tuan10/ThucHanh_11](./Tuan10/ThucHanh_11/) |
| 11 | Bài thực hành giữa kỳ | [Tuan11/ThucHanhGiuaKy](./Tuan11/ThucHanhGiuaKy/) |
| 12 | Thư mục dành cho nội dung tuần 12 | [Tuan12](./Tuan12/) |

Tham khảo tài liệu chi tiết:

- [Thực hành tuần 07–08](./Tuan07/ThucHanh_7/README.md)
- [Thực hành tuần 08–09](./Tuan08/README.md)
- [Thực hành tuần 09](./Tuan09/README.md)
- [Thực hành web Lab 4–6](./Tuan10/ThucHanh_11/README.md)

## Nhật ký học tập

### Tuần 02 — C# và lập trình hướng đối tượng

- Làm quen với cú pháp C#, namespace, biến, kiểu dữ liệu và cấu trúc điều khiển.
- Viết chương trình console theo hướng đối tượng.
- Sử dụng class, object, property, constructor, inheritance và polymorphism.
- Hệ thống hóa cách tổ chức mã nguồn thành các lớp và phương thức.

### Tuần 03 — LINQ

- Viết truy vấn bằng cả Query Syntax và Method Syntax.
- Sử dụng `Where`, `Select`, `OrderBy`, `GroupBy`, `Count`, `Sum`, `Min`, `Max` và `Distinct`.
- Thực hành truy vấn trên mảng, chuỗi và `List<T>`.
- Sử dụng inner join, left join, aggregation và phân nhóm dữ liệu.

### Tuần 04 — Windows Forms cơ bản

- Tạo ứng dụng desktop bằng Windows Forms trên .NET.
- Sử dụng các control giao diện và xử lý sự kiện.
- Tổ chức xử lý dữ liệu trong form bằng các phương thức và class C#.
- Làm quen với quy trình thiết kế, chạy và kiểm thử ứng dụng WinForms.

### Tuần 05 — Windows Forms nâng cao

- Xây dựng ứng dụng desktop với nhiều form và luồng điều hướng.
- Sử dụng menu, control nhập liệu và xử lý dữ liệu qua giao diện.
- Tách bài toán thành các form và xử lý chức năng riêng biệt.
- Hoàn thiện thao tác người dùng theo từng bài thực hành.

### Tuần 06 — ADO.NET và SQL Server

- Kết nối ứng dụng C# với SQL Server.
- Thực hiện truy vấn dữ liệu bằng ADO.NET.
- Viết các thao tác thêm, sửa, xóa và tìm kiếm dữ liệu.
- Hiểu luồng dữ liệu giữa giao diện Windows Forms, command và cơ sở dữ liệu.

### Tuần 07 — Dữ liệu nâng cao và báo cáo

- Sử dụng `DataSet`, `DataTable` và `DataAdapter`.
- Đồng bộ dữ liệu giữa ứng dụng và SQL Server.
- Thực hành transaction và xử lý dữ liệu dạng tập hợp.
- Tạo báo cáo bằng Crystal Reports trong Visual Studio.

### Tuần 08 — LINQ to SQL và Entity Framework

- Ánh xạ bảng cơ sở dữ liệu thành lớp C#.
- Sử dụng LINQ to SQL với file `.dbml`.
- Làm quen với mô hình EDM và Entity Framework 6.
- So sánh cách truy cập dữ liệu bằng ADO.NET, LINQ to SQL và Entity Framework.

### Tuần 09 — ASP.NET Core MVC

- Hiểu luồng request trong mô hình MVC.
- Xây dựng Controller, View và route cho ứng dụng web.
- Quản lý danh mục và sản phẩm bằng Razor View.
- Tách repository khỏi controller để kiểm soát truy cập dữ liệu.
- Thực hành tải, hiển thị, cập nhật và xóa dữ liệu sản phẩm.

### Tuần 10 — Identity, EF Core và REST API

- Tích hợp ASP.NET Core Identity để đăng ký, đăng nhập và phân quyền.
- Tạo Admin Area để quản lý người dùng, sản phẩm, danh mục và đơn hàng.
- Sử dụng EF Core và SQL Server để lưu dữ liệu.
- Quản lý giỏ hàng bằng session, đặt hàng và xem đơn theo tài khoản.
- Xây dựng REST API cho sản phẩm.
- Thêm Swagger và giao diện `fetch` để kiểm thử API.

### Tuần 11 — Bài thực hành giữa kỳ

- Tổ chức lại kiến thức về Windows Forms và truy cập cơ sở dữ liệu.
- Thực hành ứng dụng quản lý học sinh, ngôn ngữ, nhân khẩu và sinh viên.
- Ôn C1/C2 bằng các bài tập độc lập trong hai nhóm đề.
- Luyện kỹ năng kết nối SQL Server, Microsoft Access và Entity Framework trong các project khác nhau.

### Tuần 12 — Tiếp tục thực hành

Thư mục [Tuan12](./Tuan12/) hiện chưa có bài nguồn hoặc README. Nội dung học tập tuần này cần bổ sung sau khi hoàn thiện project.

## Môi trường chạy

### Windows Forms và ADO.NET

- Windows 10 hoặc Windows 11.
- Visual Studio 2022 có workload **.NET desktop development**.
- .NET Framework 4.8 Developer Pack cho project framework.
- SQL Server hoặc SQL Server Express LocalDB.

### ASP.NET Core

- Visual Studio 2022 có workload **ASP.NET and web development**.
- .NET SDK phù hợp với project; các lab web trong tuần 10 sử dụng **.NET 6**.
- SQL Server Express LocalDB.

## Chạy project

### .NET SDK

Mở terminal tại thư mục gốc repository:

```powershell
cd "Tuan09"
dotnet restore
dotnet run
```

Thay `Tuan09` bằng thư mục chứa project `.csproj` cần chạy. Mỗi project có thể yêu cầu một connection string hoặc cơ sở dữ liệu riêng.

### Windows Forms, LINQ to SQL và Entity Framework

1. Mở solution tương ứng trong thư mục `Tuan06` đến `Tuan11`.
2. Chọn project bằng **Set as Startup Project**.
3. Khôi phục package nếu Visual Studio yêu cầu.
4. Cấu hình cơ sở dữ liệu nếu project sử dụng SQL Server.
5. Nhấn `F5` để chạy.

## Cấu trúc repository

```text
CSharp/
├── Tuan02/                    # C# cơ bản và OOP
├── Tuan03/                    # LINQ
├── Tuan04/                    # Windows Forms cơ bản
├── Tuan05/                    # Windows Forms nâng cao
├── Tuan06/                    # ADO.NET và SQL Server
├── Tuan07/                    # DataSet và báo cáo
├── Tuan08/                    # LINQ to SQL và Entity Framework
├── Tuan09/                    # ASP.NET Core MVC
├── Tuan10/                    # Identity, EF Core, giỏ hàng và API
├── Tuan11/                    # Bài thực hành giữa kỳ
├── Tuan12/                    # Nội dung tuần 12
├── docs/
│   └── images/                # Sơ đồ và tài nguyên tài liệu
└── README.md
```

Các thư mục `bin/` và `obj/` do quá trình build tạo ra. Không sửa trực tiếp nội dung trong đó.

## Cơ sở dữ liệu

Các project desktop có thể dùng:

- SQL Server Express LocalDB tại `(localdb)\MSSQLLocalDB`.
- SQL Server instance local hoặc remote.
- File `.sql`/`Setup.sql` kèm project để tạo và nạp dữ liệu.

Các lab ASP.NET Core trong tuần 10 tạo database bằng `Database.EnsureCreatedAsync()` ở lần chạy đầu. Các lab khác có thể dùng script hoặc configuration riêng. Kiểm tra `App.config` hoặc `appsettings.json` trước khi chạy để xác nhận connection string.

## Thông tin sinh viên

| Thông tin | Chi tiết |
| --- | --- |
| Sinh viên | Lê Nguyễn Anh Bảo |
| MSSV | `3124411026` |
| Lớp | `DCT124C3` |
| Giảng viên | Đỗ Như Tài |
| Trường | Đại học Sài Gòn |
| Năm học | 2026–2027 |

## Đóng góp

Repository phục vụ mục đích học tập và thực hành. Khi đóng góp, hãy tạo nhánh riêng và mô tả rõ thay đổi:

```powershell
git switch -c feature/ten-tinh-nang
git add .
git commit -m "Bổ sung bài thực hành"
git push origin feature/ten-tinh-nang
```

Sau đó tạo Pull Request trên GitHub.
