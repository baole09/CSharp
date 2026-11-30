using System;
using System.Collections.Generic;
namespace C1.NgonNgu
{
    public sealed class HocSinh
    {
        public string MaHS { get; }
        public string HoLot { get; }
        public string TenHS { get; }
        public bool GioiTinh { get; }
        public int NamSinh { get; }
        public HocSinh(string ma, string hoLot, string ten, bool nam, int namSinh)
        {
            if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten)) throw new ArgumentException("Mã và tên học sinh không được trống.");
            if (namSinh < 1900 || namSinh > DateTime.Today.Year) throw new ArgumentOutOfRangeException(nameof(namSinh));
            MaHS = ma.Trim(); HoLot = (hoLot ?? "").Trim(); TenHS = ten.Trim(); GioiTinh = nam; NamSinh = namSinh;
        }
        public override string ToString() => $"{MaHS} | {HoLot} {TenHS} | {(GioiTinh ? "Nam" : "Nữ")} | {NamSinh}";
    }
    public sealed class LopHoc
    {
        private readonly List<HocSinh> dsHocSinh = new List<HocSinh>();
        public string MaLop { get; }
        public string TenLop { get; }
        public int SiSo => dsHocSinh.Count;
        public HocSinh this[int i] => dsHocSinh[i];
        public LopHoc(string maLop, string tenLop)
        {
            MaLop = maLop ?? throw new ArgumentNullException(nameof(maLop));
            TenLop = tenLop ?? throw new ArgumentNullException(nameof(tenLop));
        }
        public void ThemHocSinh(HocSinh hs)
        {
            if (hs == null) throw new ArgumentNullException(nameof(hs));
            if (dsHocSinh.Exists(x => x.MaHS == hs.MaHS)) throw new InvalidOperationException("Trùng mã học sinh.");
            dsHocSinh.Add(hs);
        }
        public static LopHoc operator +(LopHoc a, LopHoc b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            var kq = new LopHoc(a.MaLop + "+" + b.MaLop, a.TenLop + " + " + b.TenLop);
            foreach (var hs in a.dsHocSinh) kq.ThemHocSinh(hs);
            foreach (var hs in b.dsHocSinh) kq.ThemHocSinh(hs);
            return kq;
        }
    }
}
