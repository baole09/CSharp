using System;
namespace C1.NgonNgu
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 1: sup.printVal() lỗi CS0103; sửa thành t.printVal() sẽ in 5, rồi Sub.");
            Console.WriteLine("Bài 1b: Init A / A.F / Init B / B.F.");
            var a = new PhanSo(5); var b = new PhanSo(1,2); var c = a + b;
            Console.WriteLine($"Bài 2: a={a}, b={b}, c={c}, phép cộng={a+b}, dạng float={(float)a} và {(float)b}");
            var lop1 = new LopHoc("10A1", "Lop 10 A1"); var lop2 = new LopHoc("10A2", "Lop 10 A2");
            lop1.ThemHocSinh(new HocSinh("01", "Nguyen Van", "A", true, 1988));
            lop2.ThemHocSinh(new HocSinh("02", "Tran Thi", "B", false, 1989));
            var lop = lop1 + lop2;
            Console.WriteLine("Bài 3: " + lop.TenLop + "; sĩ số " + lop.SiSo);
            for (int i=0; i<lop.SiSo; i++) Console.WriteLine(lop[i]);
            var phieu = new PhieuThuePhong("Nguyen Van A", new DateTime(2026,11,1), new DateTime(2026,11,9), LoaiPhong.A);
            Console.WriteLine($"Bài 4: {phieu.SoNgay} ngày × {phieu.DonGia:N0} - giảm {phieu.TienGiam:N0} = {phieu.ThanhTien:N0} đồng");
        }
    }
}
