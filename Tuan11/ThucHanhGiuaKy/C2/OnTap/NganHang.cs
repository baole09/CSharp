using System;
using System.Collections.Generic;
namespace C2.OnTap
{
    public sealed class TaiKhoan
    {
        public string SoTK { get; }
        public string HoTenTK { get; }
        public string CMND { get; }
        public decimal SoDu { get; }
        public DateTime NgayLap { get; }
        public TaiKhoan(string so, string ten, string cmnd, decimal soDu)
        {
            if(string.IsNullOrWhiteSpace(so)||string.IsNullOrWhiteSpace(ten)||string.IsNullOrWhiteSpace(cmnd)||soDu<0)throw new ArgumentException("Thông tin tài khoản không hợp lệ.");
            SoTK=so.Trim();HoTenTK=ten.Trim();CMND=cmnd.Trim();SoDu=soDu;NgayLap=DateTime.Today;
        }
        public override string ToString()=>$"{SoTK} | {HoTenTK} | CMND {CMND} | {SoDu:N0} đồng | {NgayLap:dd/MM/yyyy}";
    }
    public sealed class NganHang
    {
        private readonly List<TaiKhoan> dsTaiKhoan=new List<TaiKhoan>();
        public string TenNganHang { get; }
        public int SoLuongTaiKhoan=>dsTaiKhoan.Count;
        public TaiKhoan this[int index]=>dsTaiKhoan[index];
        public NganHang(string ten) { TenNganHang=ten ?? throw new ArgumentNullException(nameof(ten)); }
        public void TaoTaiKhoan(TaiKhoan tk)
        {if(tk==null)throw new ArgumentNullException(nameof(tk));if(dsTaiKhoan.Exists(x=>x.SoTK==tk.SoTK))throw new InvalidOperationException("Trùng số tài khoản.");dsTaiKhoan.Add(tk);}
        public void TaoTaiKhoan(string so,string ten,string cmnd,decimal soDu)=>TaoTaiKhoan(new TaiKhoan(so,ten,cmnd,soDu));
        public decimal TongSoDu(){decimal sum=0;foreach(var tk in dsTaiKhoan)sum+=tk.SoDu;return sum;}
        public static NganHang operator +(NganHang a,NganHang b)
        {if(a==null||b==null)throw new ArgumentNullException();var c=new NganHang(a.TenNganHang+" + "+b.TenNganHang);
         foreach(var x in a.dsTaiKhoan)c.TaoTaiKhoan(x);foreach(var x in b.dsTaiKhoan)c.TaoTaiKhoan(x);return c;}
    }
}
