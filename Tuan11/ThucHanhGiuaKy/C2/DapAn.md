# C2 – Bài tập ôn tập 2: đáp án và giải thích

Ký hiệu a/b/c/d giữ đúng thứ tự trong PDF. Một số câu trắc nghiệm dùng thuật ngữ .NET/ASP.NET Web Forms cũ hoặc không ghi “chọn nhiều”; những chỗ mơ hồ được giải thích ngay bên dưới để tránh học thuộc sai.

## I. Ngôn ngữ lập trình C# (40 câu)

| Câu | Đáp án / kết quả | Giải thích ngắn |
| --- | --- | --- |
| 1 | a, b, c, d theo cách gọi **nền tảng .NET đời đầu** | Visual Studio .NET, .NET Framework, .NET Services và .NET Enterprise (Servers) từng được nhóm dưới tên .NET Platform. Từ “.NET Service/Enterprise” trong đề là tên rút gọn, không phải thành phần bên trong .NET Framework. |
| 2 | b | .NET Framework hỗ trợ ứng dụng desktop, web và web service. |
| 3 | c, d | JIT dịch **IL → mã máy** khi một phương thức cần chạy; không dịch mã máy thành IL và không mặc định dịch mọi phương thức chưa gọi. |
| 4 | d | Managed code được viết/biên dịch để thực thi dưới CLR. |
| 5 | c | `System.Process` không phải namespace chuẩn; các namespace còn lại tồn tại trong FCL. Lớp `Process` ở `System.Diagnostics`. |
| 6 | d | Garbage Collector thu hồi các đối tượng managed không còn truy cập được. |
| 7 | b, d | Hai phần chính là CLR và Framework Class Library. JIT là một bộ phận/cơ chế của CLR, không phải thành phần ngang hàng. |
| 8 | a | Trình biên dịch C# thông thường tạo CIL/IL và metadata trong assembly. |
| 9 | a, b, d | CLR cung cấp kiểm tra kiểu, GC và cơ chế kiểm chứng/an toàn bộ nhớ cho mã managed hợp lệ; không tạo tiến trình riêng cho từng ứng dụng. Không phải mọi thao tác unsafe/native đều tự động an toàn. |
| 10 | b | Biến cục bộ được khai báo trong phương thức hoặc khối lệnh. |
| 11 | b | Mảng chữ nhật hai chiều truy xuất `myArray[1,3]`. |
| 12 | a | `try` bao đoạn mã có khả năng phát sinh exception; `catch` xử lý nó. |
| 13 | a, c | Array và string là kiểu tham chiếu; struct và enum là kiểu giá trị. |
| 14 | d (a và c đều làm được) | Truyền một **tham chiếu đối tượng theo giá trị** là đủ để sửa trạng thái đối tượng; dùng `ref` cũng sửa được trạng thái mà không buộc gán lại tham chiếu. Nếu hỏi cách đơn giản nhất, chọn c; câu hỏi thiếu điều kiện để loại a. |
| 15 | d nếu xét 4 tổ hợp | Xét 2 loại đối số (kiểu giá trị/kiểu tham chiếu) × 2 cách truyền (theo giá trị/theo tham chiếu) là 4 tình huống. Đề không cho biết đang đếm theo quy ước nào; nếu chỉ hỏi “có mấy cơ chế truyền” thì là 2. |
| 16 | c – `data=7` | `obj` là bản sao của tham chiếu; gán `obj = new AnotherClass()` không thay `at` ở caller. |
| 17 | d – in `5` | Đây là mảng răng cưa `int[][]`; hàng thứ hai là `{2,3,4,5}`, chỉ số `[1][3]` lấy 5. Các lựa chọn khác sai cú pháp hoặc kích thước. |
| 18 | c – `2 6 3 6` | `a.Length=2`, `a[1].Length=6`, `a[0].GetLength(1)=3`, `a[1][2,1]=6`; format dùng thứ tự `{0} {2} {1} {3}`. |
| 19 | Xem bảng điền phía dưới | Kiểm tra chia hết từ 2 đến căn bậc hai của n. |
| 20 | Xem bảng điền phía dưới | Thuật toán Euclid với phần dư. |
| 21 | Xem bảng điền phía dưới | `ref` cho phép phương thức gán một mảng mới trở lại biến ở caller. |
| 22 | a – `a[i,j][k][m,n,p]` | Bên ngoài `[,]`, phần tử là `[]`, rồi một mảng `[,,]`. |
| 23 | c | `Length`, `GetLength(0)`, `Rank`, `GetLength(1)` theo đúng thứ tự yêu cầu. |
| 24 | d | `Dictionary<string,int>` cho khóa chuỗi `"H"`; khóa `char` phải viết `'H'`. |
| 25 | b | `List<int>.Count` là số phần tử. |
| 26 | b – ký hiệu `@` | Cú pháp đúng là `@"..."` cho verbatim string; dấu `\` không cần escape như chuỗi thường. Nếu cần cả nội suy: `$@"..."`. |
| 27 | d | `String` ở namespace `System`, không ở `System.Text`. |
| 28 | b | `s.LastIndexOf` tìm vị trí xuất hiện cuối cùng. |
| 29 | a | `string.Join` nối chuỗi với dấu phân cách. |
| 30 | d | Gọi `ToString()` trên một **giá trị số**, ví dụ `int n=5; string s=n.ToString();`. Đề ghi “chuỗi s” chưa đúng với ý ép số sang chuỗi. |
| 31 | b | `StreamReader.EndOfStream`. |
| 32 | `DDBB` | `D` override slot mới do `C` khai báo: `d.M()` và `c.M()` in D. `B`/`A` nhìn slot virtual gốc đã được `B` override: in B hai lần. |
| 33 | 4 dòng `Init A`, `A.F`, `Init B`, `B.F` | Static constructor chạy trước lần gọi F tương ứng. |
| 34 | Project `OnTap` – `NganHang.cs` | Constructor, overload `TaoTaiKhoan`, `TenNganHang`, `SoLuongTaiKhoan`, indexer, toán tử `+`, `TongSoDu()`. Tổng ví dụ = 3.100.000. |
| 35 | Project `OnTap` – `CuaHang.cs` | Constructor, overload `ThemHangMoi`, indexer, toán tử `+`, `TongGiaTriHangHoa()`. Theo ví dụ: 3 × 3.000.000 + 5 × 180.000 = 9.900.000. |
| 36 | Project `OnTap` – `PhanSo.cs` | Tương tự C1: hai constructor, `ToString`, `+`, `(float)`. `5/1 + 1/2 = 11/2`. Sửa cú pháp C++ `PhanSo a(5)` thành `new PhanSo(5)`. |
| 37 | Lỗi `sup` chưa khai báo | Tương tự C1 bài 1a; nếu thay `sup` bằng `t` thì xuất `5,` rồi `Sub`. |
| 38 | 4 dòng `Init A`, `A.F`, `Init B`, `B.F` | Lặp lại câu 33. |
| 39 | `DDBB` | Lặp lại câu 32. Phần đóng ngoặc của đoạn code trong PDF bị cắt ở trang 8, nhưng phần lời gọi đã đủ xác định kết quả. |
| 40 | Project `OnTap` – `Program.TangDan` | Duyệt từ chỉ số 1; nếu `a[i] <= a[i-1]` thì sai. `{1,3,5,10}` → True; `{1,6,9,2}` → False. Mảng bằng nhau liên tiếp không được gọi là tăng **nghiêm ngặt**. |

**Câu 19 – điền chỗ trống:** `[1] = Convert.ToInt32`, `[2] = i <= n / i`, `[3] = n % i == 0`, `[4] = lant`, `[5] = {0}` (bên trong chuỗi format). Dùng `n / i` để tránh `i*i` tràn số nguyên. Ví dụ phần lặp:

```csharp
for (i = 2; i <= n / i && lant; i++)
    if (n % i == 0) lant = false;
Console.WriteLine(lant ? "So {0} la so nguyen to!" : "So {0} khong la so nguyen to!", n);
```

**Câu 20 – điền chỗ trống:** `[1] = Convert.ToInt32`, `[2] = b == 0`, `[3] = tb != 0`, `[4] = t % tb`, `[5] = ta, b, a`. Đặt ba đối số `ta, b, a` vì format `"{2} và {1} là {0}"`; khi nhập âm có thể lấy trị tuyệt đối trước thuật toán.

**Câu 21 – điền chỗ trống:** `[1] = ref`, `[2] = a.Length`, `[3] = int ai in a`, `[4] = tong += a[i]`, `[5] = ref`. Lời gọi là `NhapMang(ref a)`; nếu không `ref`, mảng mới chỉ gán cho biến cục bộ trong phương thức.

## II. Lập trình web với ASP.NET (10 câu)

Phần này hỏi **ASP.NET Web Forms (`.aspx`)**, khác ASP.NET Core MVC của các bài lab trước.

| Câu | Đáp án | Giải thích |
| --- | --- | --- |
| 1 | B | Ứng dụng web điển hình dùng mô hình client/server; Internet công cộng không phải điều kiện bắt buộc (có thể chạy intranet/local). |
| 2 | D theo ý đề (A, B, C đúng) | Server chạy phần xử lý, client cần trình duyệt chứ không phải cài riêng ứng dụng web, web service là một loại dịch vụ trên web. |
| 3 | A theo cách dạy Web Forms/IIS cũ | Virtual directory có thể xác định đường dẫn ứng dụng; **URL đầy đủ** còn gồm scheme/host/port và routing, nên câu hỏi bị thiếu điều kiện. |
| 4 | A và B | ASP.NET Web Forms hỗ trợ code server bằng C# và Visual Basic. Đề thiếu nhãn “chọn nhiều”. |
| 5 | C nếu hỏi môi trường thực thi server; B nếu hỏi công cụ xem trang | CLR cần cho ASP.NET Web Forms chạy server; người dùng cần trình duyệt hoặc HTTP client để xem kết quả. Không có một lựa chọn đơn lẻ bao quát cả hai. |
| 6 | A | Một trang `.aspx` thông thường gửi HTML để trình duyệt hiển thị. |
| 7 | B | Phần code biên dịch thành assembly DLL (tùy cách triển khai Web Forms). |
| 8 | A | Viết `<script runat="server"> ... </script>`; đề rút gọn thành `<Script>`. |
| 9 | A | Trong bốn đáp án, `Page_Init` diễn ra trước `Page_Load`; vòng đời thật còn có giai đoạn PreInit trước Init. |
| 10 | C | PostBack là khái niệm đặc trưng của ASP.NET Web Forms. |

## III. Lập trình cơ sở dữ liệu

- **Bài 1:** project `HocSinhDB`: `Setup.sql`, `Schema.png`, form `FrmDanhSachHocSinh`, chọn ADO.NET hoặc LINQ to SQL lúc mở, combobox lớp, danh sách học sinh, sĩ số, thoát có xác nhận.
- **Bài 2:** project `QuanLySinhVien`: `Setup.sql`, `Schema.png`, form `FrmQuanLySinhVien`, chọn ADO.NET hoặc LINQ to SQL lúc mở; nạp/thêm/cập nhật/xóa, chọn dòng để đưa về biểu mẫu, tuổi phải **lớn hơn** 18, thoát có xác nhận.

Cơ sở dữ liệu Bài 2 dùng bảng `Lop` theo phần mô tả bảng trong đề. Chữ `LopHoc` trong tiêu đề của đoạn mô tả là tên gọi chung của lớp học, không phải tên bảng trong script này.

### Tài liệu kiểm tra khái niệm

- Microsoft Learn, [Managed Execution Process](https://learn.microsoft.com/dotnet/standard/managed-execution-process): luồng IL → JIT → mã máy và runtime.
- Microsoft Learn, [What is managed code?](https://learn.microsoft.com/dotnet/standard/managed-code): managed code, CLR và các dịch vụ runtime.
- Microsoft Learn, [ASP.NET Page Life Cycle Overview](https://learn.microsoft.com/previous-versions/aspnet/ms178472(v=vs.100)): giai đoạn Init/Load của Web Forms.
