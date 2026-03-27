using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models;

namespace WebBanDienThoai.Controllers
{
    public class ThongKeController : Controller
    {
        // GET: ThongKe
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);

        public ActionResult Index()
        {
            var thongKe = db.KhachHangs
                .Select(k => new ThongKeKhachHangViewModel
                {
                    MaKH = k.MaKH,
                    TenKH = k.TenKH,
                    SoDonHang = db.DonHangs.Count(d => d.MaKH == k.MaKH),
                    TongChiTieu = db.DonHangs.Where(d => d.MaKH == k.MaKH).Sum(d => d.TongTien) ?? 0
                })
                .OrderByDescending(t => t.TongChiTieu)
                .ToList();

            ViewBag.TongDoanhThu = thongKe.Sum(t => t.TongChiTieu);
            ViewBag.TongKhachHang = thongKe.Count;
            ViewBag.TongDonHang = thongKe.Sum(t => t.SoDonHang);

            return View(thongKe);
        }

        // GET: Chi tiết đơn hàng của khách hàng
        public ActionResult DonHangCuaKhach(int maKH)
        {
            if (Session["IsAdmin"] == null || !(bool)Session["IsAdmin"])
            {
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            var khachHang = db.KhachHangs.FirstOrDefault(k => k.MaKH == maKH);
            if (khachHang == null)
            {
                return HttpNotFound();
            }

            var donHangs = db.DonHangs
                .Where(d => d.MaKH == maKH)
                .OrderByDescending(d => d.NgayDat)
                .ToList();

            ViewBag.TenKH = khachHang.TenKH;
            return View(donHangs);
        }

        public ActionResult ChiTietDonHangAdmin(int id)
        {
            if (Session["IsAdmin"] == null || !(bool)Session["IsAdmin"])
            {
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            var donHang = db.DonHangs.FirstOrDefault(dh => dh.MaDH == id);
            if (donHang == null)
            {
                return HttpNotFound();
            }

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

            var khachHang = db.KhachHangs.FirstOrDefault(k => k.MaKH == donHang.MaKH);

            ViewBag.MaDH = donHang.MaDH;
            ViewBag.MaKH = donHang.MaKH;
            ViewBag.TenKH = khachHang != null ? khachHang.TenKH : "Không xác định";
            ViewBag.NgayDat = donHang.NgayDat;
            ViewBag.TrangThai = donHang.TrangThai;
            ViewBag.TongTien = donHang.TongTien;
            ViewBag.PhiVanChuyen = donHang.PhiVanChuyen;
            ViewBag.TongCong = donHang.TongTien + donHang.PhiVanChuyen;

            return View(chiTiet);
        }
    }
}