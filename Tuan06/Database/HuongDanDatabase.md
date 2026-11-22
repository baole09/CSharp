# Cơ sở dữ liệu Lab06

## Cách 1 Tạo bằng SQL

1. Mở SSMS và kết nối SQL Server bằng Windows Authentication.
2. File → Open → File, chọn `QLSinhVien.sql`, bấm Execute hoặc F5.
3. Làm tương tự với `QLCuaHang.sql`.
4. Refresh Databases; mở Tables để xem các bảng, chọn Select Top 1000 Rows để xem dữ liệu.

Mỗi script có `CREATE DATABASE`, `CREATE TABLE`, PK, FK, CHECK và `INSERT` dữ liệu mẫu. Script không xóa CSDL có sẵn. Nếu máy đã có CSDL cùng tên nhưng khác cấu trúc, nên dùng một instance SQL Server thực hành riêng.

## Cách 2 Restore database có sẵn

Hai file `.bak` là bản sao lưu thật từ SQL Server 2025, đã kiểm tra hợp lệ.

1. Trong SSMS, nhấp phải **Databases → Restore Database**.
2. Source chọn **Device**, bấm **… → Add**, chọn `QLSinhVien.bak`.
3. Đặt Destination Database là **QLSinhVien**. Trong Files, chọn đường dẫn MDF và LDF phù hợp với máy nếu cần. Nếu dùng cùng instance đã có CSDL này, chỉ Restore vào CSDL mới khi đã chủ động chọn tên và đường dẫn khác.
4. Bấm OK. Làm tương tự với `QLCuaHang.bak` và tên **QLCuaHang**.
5. Nếu dịch vụ SQL Server không đọc được file trong thư mục người dùng, chép BAK vào thư mục Backup của instance rồi chọn lại trong SSMS.

Không bật Overwrite để ghi đè CSDL đang dùng. Máy dùng SQL Server trước 2025 hãy chọn cách tạo bằng SQL.

## Các bảng

| CSDL | Bảng và quan hệ |
|---|---|
| QLSinhVien | Khoa → Lop → SinhVien → Diem; MonHoc → Diem |
| QLCuaHang | SANPHAM → TONKHO, CHITIET_HOADON; HOADON → CHITIET_HOADON |

QLSinhVien có ít nhất 5 dòng mẫu mỗi bảng; dữ liệu họ tên/ngày sinh là dữ liệu thực hành. QLCuaHang có Trà xanh, Mực dấu, Cafe với tồn đầu 50 theo đề. Backup còn có bản ghi tồn ngày chụp kết quả; file SQL giữ dữ liệu gốc của đề, chương trình tự chuyển tồn sang hôm nay khi chọn Tạo tồn kho.

## Chuỗi kết nối trong code

Mỗi bài có `Database.cs`, mặc định server `.` và Windows Authentication. Sửa biến `server` theo máy của mình. Tên catalog là `QLSinhVien` cho 11 bài đầu và `QLCuaHang` cho bài cửa hàng; không cần cấu hình qua tệp chạy lệnh.
