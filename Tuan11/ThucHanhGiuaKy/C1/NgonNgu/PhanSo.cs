using System;
namespace C1.NgonNgu
{
    public sealed class PhanSo
    {
        private readonly int m_nTuSo;
        private readonly int m_nMauSo;
        public PhanSo(int tuSo) : this(tuSo, 1) { }
        public PhanSo(int tuSo, int mauSo)
        {
            if (mauSo == 0) throw new ArgumentException("Mẫu số phải khác 0.", nameof(mauSo));
            if (mauSo < 0) { tuSo = checked(-tuSo); mauSo = checked(-mauSo); }
            int ucln = Ucln(tuSo, mauSo);
            m_nTuSo = tuSo / ucln;
            m_nMauSo = mauSo / ucln;
        }
        private static int Ucln(int a, int b)
        {
            long x = Math.Abs((long)a), y = Math.Abs((long)b);
            while (y != 0) { long r = x % y; x = y; y = r; }
            return (int)x;
        }
        public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            return new PhanSo(checked(a.m_nTuSo * b.m_nMauSo + b.m_nTuSo * a.m_nMauSo), checked(a.m_nMauSo * b.m_nMauSo));
        }
        public static explicit operator float(PhanSo a) => (float)a.m_nTuSo / a.m_nMauSo;
        public override string ToString() => m_nTuSo + "/" + m_nMauSo;
    }
}
