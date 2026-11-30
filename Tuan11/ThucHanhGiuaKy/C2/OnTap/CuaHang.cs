using System;
using System.Collections.Generic;
namespace C2.OnTap
{
    public sealed class HangHoa
    {
        public string MaHH { get; }
        public string TenHang { get; }
        public string DVT { get; }
        public int SoLuong { get; }
        public decimal DonGia { get; }
        // Theo thứ tự của ví dụ trong đề: số lượng trước, đơn giá sau.
        public HangHoa(string ma,string ten,string dvt,int soLuong,decimal donGia)
        {if(string.IsNullOrWhiteSpace(ma)||string.IsNullOrWhiteSpace(ten)||soLuong<0||donGia<0)throw new ArgumentException("Hàng hóa không hợp lệ.");
         MaHH=ma.Trim();TenHang=ten.Trim();DVT=dvt??"";SoLuong=soLuong;DonGia=donGia;}
        public override string ToString()=>$"{MaHH} | {TenHang} | {SoLuong} {DVT} × {DonGia:N0} = {SoLuong*DonGia:N0}";
    }
    public sealed class CuaHang
    {
        private readonly List<HangHoa> dsHangHoa=new List<HangHoa>();
        public string TenCuaHang { get; }
        public int SoHangHoa=>dsHangHoa.Count;
        public HangHoa this[int index]=>dsHangHoa[index];
        public CuaHang(string ten){TenCuaHang=ten ?? throw new ArgumentNullException(nameof(ten));}
        public void ThemHangMoi(HangHoa item)
        {if(item==null)throw new ArgumentNullException(nameof(item));if(dsHangHoa.Exists(x=>x.MaHH==item.MaHH))throw new InvalidOperationException("Trùng mã hàng.");dsHangHoa.Add(item);}
        public void ThemHangMoi(string ma,string ten,string dvt,int soLuong,decimal donGia)=>ThemHangMoi(new HangHoa(ma,ten,dvt,soLuong,donGia));
        public decimal TongGiaTriHangHoa(){decimal sum=0;foreach(var item in dsHangHoa)sum+=item.DonGia*item.SoLuong;return sum;}
        public static CuaHang operator +(CuaHang a,CuaHang b)
        {if(a==null||b==null)throw new ArgumentNullException();var c=new CuaHang(a.TenCuaHang+" + "+b.TenCuaHang);
         foreach(var x in a.dsHangHoa)c.ThemHangMoi(x);foreach(var x in b.dsHangHoa)c.ThemHangMoi(x);return c;}
    }
}
