using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models; // Assuming you have a Models namespace for your application
namespace WebBanDienThoai.Controllers
{
    public class KhachHangController : Controller
    {
        // GET: KhachHang
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);
        public ActionResult ThongTin()
        {
            var sessionUser = Session["MaNguoiDung"] as KhachHang;
            if (sessionUser == null)
            {
                TempData["SuccessMessage"] = "Vui lòng đăng nhập để xem thông tin tài khoản.";
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            var thongtin = db.KhachHangs.FirstOrDefault(kh => kh.MaKH == sessionUser.MaKH);
            if (thongtin == null)
            {
                TempData["SuccessMessage"] = "Không tìm thấy thông tin tài khoản.";
                return RedirectToAction("Index", "Home");
            }

            return View(thongtin);
        }

        public ActionResult SanPhamDaDanhGia(bool cuaToi = false)
        {
            var sessionUser = Session["MaNguoiDung"] as KhachHang;

            if (cuaToi && sessionUser == null)
            {
                TempData["SuccessMessage"] = "Vui lòng đăng nhập để xem sản phẩm đã đánh giá.";
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            var danhGiaQuery = from dg in db.DanhGias
                            join sp in db.SanPhams on dg.MaSP equals sp.MaSP
                            join kh in db.KhachHangs on dg.MaKH equals kh.MaKH
                            where dg.TrangThai == true
                            orderby dg.NgayDanhGia descending
                            select new ChiTietDonHangViewModel
                            {
                                tMaSP = sp.MaSP,
                                tTenSP = sp.TenSP,
                                tHinhAnh = db.HinhAnhSPs
                                    .Where(h => h.MaSP == sp.MaSP && h.LaAnhChinh == true)
                                    .Select(h => h.URLHinh)
                                    .FirstOrDefault() ?? "no-image.jpg",
                                SaoDanhGia = dg.Sao,
                                NoiDungDanhGia = dg.NoiDung,
                                NguoiDanhGia = kh.TenKH
                            };

            if (cuaToi && sessionUser != null)
            {
                danhGiaQuery = from dg in db.DanhGias
                               join sp in db.SanPhams on dg.MaSP equals sp.MaSP
                               join kh in db.KhachHangs on dg.MaKH equals kh.MaKH
                               where dg.TrangThai == true && dg.MaKH == sessionUser.MaKH
                               orderby dg.NgayDanhGia descending
                               select new ChiTietDonHangViewModel
                               {
                                   tMaSP = sp.MaSP,
                                   tTenSP = sp.TenSP,
                                   tHinhAnh = db.HinhAnhSPs
                                       .Where(h => h.MaSP == sp.MaSP && h.LaAnhChinh == true)
                                       .Select(h => h.URLHinh)
                                       .FirstOrDefault() ?? "no-image.jpg",
                                   SaoDanhGia = dg.Sao,
                                   NoiDungDanhGia = dg.NoiDung,
                                   NguoiDanhGia = kh.TenKH
                               };
            }

            var danhSach = danhGiaQuery.ToList();

            ViewBag.CuaToi = cuaToi;

            return View(danhSach);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThongTin(FormCollection collection)
        {
            var sessionUser = Session["MaNguoiDung"] as KhachHang;
            if (sessionUser == null)
            {
                TempData["SuccessMessage"] = "Vui lòng đăng nhập để cập nhật thông tin.";
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            var khachHang = db.KhachHangs.FirstOrDefault(kh => kh.MaKH == sessionUser.MaKH);
            if (khachHang == null)
            {
                TempData["SuccessMessage"] = "Không tìm thấy thông tin tài khoản.";
                return RedirectToAction("Index", "Home");
            }

            var tenKH = (collection["TenKH"] ?? string.Empty).Trim();
            var sdt = (collection["SDT"] ?? string.Empty).Trim();
            var email = (collection["Email"] ?? string.Empty).Trim();
            var diaChi = (collection["DiaChi"] ?? string.Empty).Trim();
            var matKhauMoi = (collection["MatKhauMoi"] ?? string.Empty).Trim();
            var xacNhanMatKhau = (collection["XacNhanMatKhau"] ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(tenKH) || string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(diaChi))
            {
                ViewBag.ErrorMessage = "Vui lòng điền đầy đủ thông tin bắt buộc.";
                return View(khachHang);
            }

            var tonTaiTenKH = db.KhachHangs.Any(k => k.MaKH != khachHang.MaKH && k.TenKH == tenKH);
            if (tonTaiTenKH)
            {
                ViewBag.ErrorMessage = "Tên đăng nhập đã tồn tại.";
                return View(khachHang);
            }

            var tonTaiEmail = db.KhachHangs.Any(k => k.MaKH != khachHang.MaKH && k.Email == email);
            if (tonTaiEmail)
            {
                ViewBag.ErrorMessage = "Email đã được sử dụng.";
                return View(khachHang);
            }

            var tonTaiSDT = db.KhachHangs.Any(k => k.MaKH != khachHang.MaKH && k.SDT == sdt);
            if (tonTaiSDT)
            {
                ViewBag.ErrorMessage = "Số điện thoại đã được sử dụng.";
                return View(khachHang);
            }

            if (!string.IsNullOrWhiteSpace(matKhauMoi) || !string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                if (matKhauMoi != xacNhanMatKhau)
                {
                    ViewBag.ErrorMessage = "Mật khẩu mới và xác nhận mật khẩu không khớp.";
                    return View(khachHang);
                }

                khachHang.MatKhauHash = matKhauMoi;
            }

            khachHang.TenKH = tenKH;
            khachHang.SDT = sdt;
            khachHang.Email = email;
            khachHang.DiaChi = diaChi;

            db.SubmitChanges();

            Session["TenDangNhap"] = khachHang.TenKH;
            Session["MaNguoiDung"] = khachHang;
            TempData["SuccessMessage"] = "Cập nhật thông tin thành công.";

            return RedirectToAction("ThongTin");
        }
    }
}