using System;
namespace C1.NgonNgu
{
    public enum LoaiPhong { A, B, C }
    public sealed class PhieuThuePhong
    {
        public string KhachHang { get; }
        public DateTime NgayBatDau { get; }
        public DateTime NgayKetThuc { get; }
        public LoaiPhong LoaiPhong { get; }
        public PhieuThuePhong(string khachHang, DateTime ngayBatDau, DateTime ngayKetThuc, LoaiPhong loai)
        {
            if (string.IsNullOrWhiteSpace(khachHang)) throw new ArgumentException("Nhập tên khách.");
            if (ngayKetThuc.Date <= ngayBatDau.Date) throw new ArgumentException("Ngày kết thúc phải sau ngày bắt đầu.");
            KhachHang = khachHang.Trim(); NgayBatDau = ngayBatDau.Date; NgayKetThuc = ngayKetThuc.Date; LoaiPhong = loai;
        }
        // Một ngày thuê là một khoảng 24 giờ từ ngày nhận đến ngày trả; không cộng cả ngày trả.
        public int SoNgay => (NgayKetThuc - NgayBatDau).Days;
        public decimal DonGia => LoaiPhong == C1.NgonNgu.LoaiPhong.A ? 220000m : LoaiPhong == C1.NgonNgu.LoaiPhong.B ? 200000m : 170000m;
        public decimal TienGoc => SoNgay * DonGia;
        public decimal TienGiam => SoNgay > 6 ? TienGoc * 0.1m : 0m;
        public decimal ThanhTien => TienGoc - TienGiam;
    }
}
