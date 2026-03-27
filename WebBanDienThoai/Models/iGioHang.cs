using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebBanDienThoai.Models; // Assuming you have a Models namespace for your application
namespace WebBanDienThoai.Models
{
    public class iGioHang
    {
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);
        public int sMaSP { get; set; } // Mã sản phẩm
        public string sTenSP { get; set; } // Tên sản phẩm
        public string sAnhChinh { get; set; } // Ảnh chính của sản phẩm

        public decimal sGiaBan { get; set; }
// Giá bán của sản phẩm
        public int sSoLuong { get; set; } // Số lượng sản phẩm trong giỏ hàng
        public decimal sThanhTien
        {
            get { return sGiaBan * sSoLuong; } // Tính thành tiền dựa trên giá bán và số lượng
        }
        public iGioHang(int maSP)
        {
            sMaSP = maSP;
            SanPham sp = db.SanPhams.Single(s => s.MaSP == sMaSP);
            sTenSP = sp.TenSP;
         
            decimal giaGoc = (decimal)sp.GiaBan;
            if (sp.MaKM != null)
            {
                KhuyenMai km = db.KhuyenMais.SingleOrDefault(k => k.MaKM == sp.MaKM);
                if (km != null)
                {
                    // Áp dụng giảm giá theo % hoặc số tiền trực tiếp
                    if (km.PhanTramGiam != null)
                    {
                        giaGoc = giaGoc * (100 - km.PhanTramGiam.Value) / 100;
                    }
                    else if (km.GiamTrucTiep != null)
                    {
                        giaGoc = giaGoc - km.GiamTrucTiep.Value;
                    }
                }
            }
            sGiaBan = giaGoc;
            sSoLuong = 1;
            sAnhChinh = db.HinhAnhSPs
                         .Where(h => h.MaSP == maSP && h.LaAnhChinh == true)
                         .Select(h => h.URLHinh)
                         .FirstOrDefault() ?? "no-image.jpg";
         
        }
    }
}