# C1 – Bài tập ôn chuyên đề C#

## Phần 1. Ngôn ngữ lập trình

- **Bài 1a:** Có lỗi biên dịch `CS0103`: biến `sup` chưa được khai báo. Trường `index` của `B` che trường của `A`, nhưng `t` có kiểu tĩnh `A`, nên `t.index` là `5`. Nếu sửa `sup.printVal()` thành `t.printVal()`, lời gọi virtual chạy phương thức ghi đè của `B`, kết quả hai dòng `5,` và `Sub`.
- **Bài 1b:** Bốn dòng là `Init A`, `A.F`, `Init B`, `B.F`; mỗi static constructor chạy trước lần sử dụng đầu tiên của kiểu tương ứng.
- **Bài 2:** `PhanSo(int)`, `PhanSo(int,int)`, `ToString`, toán tử `+`, phép ép tường minh `float` và rút gọn phân số. Cú pháp `PhanSo a(5)` và `float(b)` trong đề là kiểu C++; C# dùng `new PhanSo(5)` và `(float)b`.
- **Bài 3:** Có constructor, `ThemHocSinh`, `SiSo`, `TenLop`, indexer và toán tử ghép lớp. Kết quả là hai học sinh.
- **Bài 4:** Giá ngày A/B/C lần lượt 220.000/200.000/170.000 đồng; thuê trên 6 ngày giảm 10%. Quy ước ngày trả không tính thêm ngày thuê. Ví dụ 8 ngày loại A: 1.760.000 − 176.000 = 1.584.000 đồng.

Chạy các bài bằng project `NgonNgu`. Mỗi bài form và cơ sở dữ liệu có project riêng tương ứng.

## Phần 2. Windows Forms

- `WinForms`: menu chọn form `frmBanHang` hoặc `frmDatVe`. `frmBanHang` dùng ListView, kiểm tra mã `HD-` + chữ số, ngày không ở tương lai và số lượng dương. `frmDatVe` dùng `DataTable` liên kết `DataGridView` và sự kiện `Validating`.
- Dòng đề ghi “Đơn giá * Số kỳ” trong form bán hàng được hiểu là **đơn giá × số lượng** theo bảng điều khiển.

## Phần 3. Cơ sở dữ liệu

- `QuanLyNhanKhau`: SQL Server, ADO.NET, xem hộ khẩu và nhân khẩu.
- `HocSinhDB`: SQL Server Express, ADO.NET; có thêm chế độ LINQ to SQL để đối chiếu với C2.
- `QLSVAccess`: Microsoft Access/ACE OLE DB, các trạng thái Load/Add/Cancel/Update/Delete/Search theo yêu cầu. Chạy script tạo `.accdb` trước khi mở form.

Mỗi project dữ liệu có `Schema.png` và script khởi tạo. Chi tiết cách chạy ở `../README.md`.
