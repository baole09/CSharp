using System;
namespace C2.OnTap
{
    internal static class Program
    {
        public static bool TangDan(int[] a)
        {if(a==null)throw new ArgumentNullException(nameof(a));for(int i=1;i<a.Length;i++)if(a[i]<=a[i-1])return false;return true;}
        private static void Main()
        {
            Console.OutputEncoding=System.Text.Encoding.UTF8;
            var nh1=new NganHang("Tài chính – Chi nhánh 1");var nh2=new NganHang("Tài chính – Chi nhánh 2");
            nh1.TaoTaiKhoan(new TaiKhoan("01","Nguyễn Văn A","12345",1000000));nh2.TaoTaiKhoan("02","Trần Thị B","24567",2100000);
            var nh=nh1+nh2;Console.WriteLine("Câu 34: "+nh.TenNganHang);
            for(int i=0;i<nh.SoLuongTaiKhoan;i++)Console.WriteLine(nh[i]);Console.WriteLine("Tổng số dư: "+nh.TongSoDu().ToString("N0"));
            var ch1=new CuaHang("Cửa hàng 1");var ch2=new CuaHang("Cửa hàng 2");
            ch1.ThemHangMoi(new HangHoa("01","Tủ lạnh Sony","Cái",3,3000000));ch2.ThemHangMoi("02","Bia Tiger","Thùng",5,180000);
            var ch=ch1+ch2;Console.WriteLine("Câu 35: "+ch.TenCuaHang);
            for(int i=0;i<ch.SoHangHoa;i++)Console.WriteLine(ch[i]);Console.WriteLine("Tổng giá trị: "+ch.TongGiaTriHangHoa().ToString("N0"));
            var a=new PhanSo(5);var b=new PhanSo(1,2);
            Console.WriteLine($"Câu 36: {a} + {b} = {a+b}; dạng float {(float)a}, {(float)b}");
            Console.WriteLine("Câu 40: a={1,3,5,10} => "+TangDan(new[]{1,3,5,10}));
            Console.WriteLine("Câu 40: b={1,6,9,2} => "+TangDan(new[]{1,6,9,2}));
        }
    }
}
