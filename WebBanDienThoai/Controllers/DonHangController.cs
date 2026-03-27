using System;
using System.Linq;
using System.Web.Mvc;
using WebBanDienThoai.Models;

namespace WebBanDienThoai.Controllers
{
    public class DonHangController : Controller
    {
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);

        public ActionResult Index()
        {
            // Kiểm tra đăng nhập
            if (Session["MaNguoiDung"] == null)
            {
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            int maKH = (Session["MaNguoiDung"] as KhachHang).MaKH;

            // Lấy danh sách đơn hàng đã thanh toán
            var donHangs = db.DonHangs
                .Where(dh => dh.MaKH == maKH && dh.TrangThai == "Đã thanh toán")
                .OrderByDescending(dh => dh.NgayDat)
                .ToList();

            return View(donHangs);
        }

        public ActionResult ChiTiet(int id)
        {
            // Kiểm tra đăng nhập
            if (Session["MaNguoiDung"] == null)
            {
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            bool isAdmin = Session["IsAdmin"] != null && (bool)Session["IsAdmin"];
            int maKH = (Session["MaNguoiDung"] as KhachHang).MaKH;

            // Admin được xem mọi đơn, khách hàng chỉ xem đơn của chính mình
            var donHang = isAdmin
                ? db.DonHangs.FirstOrDefault(dh => dh.MaDH == id)
                : db.DonHangs.FirstOrDefault(dh => dh.MaDH == id && dh.MaKH == maKH);
            if (donHang == null)
            {
                return HttpNotFound();
            }

            // Lấy chi tiết đơn hàng
            var chiTiet = db.ChiTietDonHangs
                .Where(ct => ct.MaDH == id)
                .Select(ct => new ChiTietDonHangViewModel
                {
                    tMaDH = ct.MaDH,
                    tMaSP = ct.MaSP,
                    tTenSP = db.SanPhams.FirstOrDefault(sp => sp.MaSP == ct.MaSP).TenSP,
                    tSoLuong = ct.SoLuong ?? 0,
                    tDonGia = ct.DonGia ?? 0,
                    tThanhTien = ct.ThanhTien ?? 0,
                    tHinhAnh = db.HinhAnhSPs
                        .Where(h => h.MaSP == ct.MaSP && h.LaAnhChinh == true)
                        .Select(h => h.URLHinh)
                        .FirstOrDefault() ?? "no-image.jpg"
                })
                .ToList();

            ViewBag.TongTien = donHang.TongTien;
            ViewBag.PhiVanChuyen = donHang.PhiVanChuyen;
            ViewBag.TongCong = donHang.TongTien + donHang.PhiVanChuyen;

            return View(chiTiet);
        }
    }
}