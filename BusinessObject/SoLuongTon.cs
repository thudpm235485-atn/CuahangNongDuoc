using System;
using System.Collections.Generic;
using System.Text;

namespace CuahangNongduoc.BusinessObject
{
    public class SoLuongTon
    {
        // RF-02.P09 #49 Replace Constructor with Factory Method
        // Trước: SanPhamController tự  new SoLuongTon(); slt.SanPham = sp; slt.SoLuong = n;
        // Sau  : SoLuongTon.Tao(sp, n)
        public static SoLuongTon Tao(SanPham sanPham, int soLuong)
        {
            SoLuongTon slt = new SoLuongTon();
            slt.m_SanPham = sanPham;
            slt.m_SoLuongTon = soLuong;
            return slt;
        }

        private SanPham m_SanPham;

        public SanPham SanPham
        {
            get { return m_SanPham; }
            set { m_SanPham = value; }
        }
        private int m_SoLuongTon;

        public int SoLuong
        {
            get { return m_SoLuongTon; }
            set { m_SoLuongTon = value; }
        }


    }
}
