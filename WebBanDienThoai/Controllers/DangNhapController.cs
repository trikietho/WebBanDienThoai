using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models; // Assuming you have a Models namespace for your application
namespace WebBanDienThoai.Controllers
{
    public class DangNhapController : Controller
    {
        // GET: DangNhap
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);

        private void EnsureAdminAccount()
        {
            var adminUser = db.KhachHangs.FirstOrDefault(k => k.TenKH == "Admin");
            if (adminUser != null)
            {
                if (adminUser.MaVT != 1)
                {
                    adminUser.MaVT = 1;
                    adminUser.TrangThai = true;
                    db.SubmitChanges();
                }
                return;
            }

            var hasAnyAdmin = db.KhachHangs.Any(k => k.MaVT == 1);
            if (hasAnyAdmin)
            {
                return;
            }

            var defaultAdmin = new KhachHang
            {
                TenKH = "Admin",
                Email = "admin@bluephone.local",
                SDT = "0900000000",
                DiaChi = "Admin Office",
                MatKhauHash = "0000",
                NgayTao = DateTime.Now,
                MaVT = 1,
                TrangThai = true
            };

            db.KhachHangs.InsertOnSubmit(defaultAdmin);
            db.SubmitChanges();
        }

        public ActionResult Dangnhap()
        {
            EnsureAdminAccount();
            return View();
        }
        [HttpPost]
        public ActionResult Dangnhap(FormCollection collection)
        {
            EnsureAdminAccount();

            var tendn = (collection["tendn"] ?? string.Empty).Trim();
            var matkhau = (collection["matkhau"] ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(tendn))
            {
                ViewBag.ErrorMessage = "Tên đăng nhập không được để trống.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(matkhau))
            {
                ViewBag.ErrorMessage = "Mật khẩu không được để trống.";
                return View();
            }

            var user = db.KhachHangs.FirstOrDefault(u =>
                u.TenKH == tendn &&
                u.MatKhauHash == matkhau &&
                u.TrangThai == true);

            if (user != null)
            {
                var isAdmin = user.MaVT == 1;
                Session["IsAdmin"] = isAdmin;
                Session["TenDangNhap"] = user.TenKH;
                Session["MaNguoiDung"] = user;
                TempData["SuccessMessage"] = "Đăng nhập thành công! Chào mừng " + user.TenKH + "!";

                if (isAdmin)
                {
                    return RedirectToAction("QuanLyKhachHang", "Admin");
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.ErrorMessage = "Tên đăng nhập hoặc mật khẩu không đúng.";
            return View();
        }
        public ActionResult Dangky()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Dangky(FormCollection collection)
        {
            var tenkh = (collection["tendn"] ?? string.Empty).Trim();
            var email = (collection["email"] ?? string.Empty).Trim();
            var sdt = (collection["sdt"] ?? string.Empty).Trim();
            var diachi = (collection["diachi"] ?? string.Empty).Trim();
            var matkhau = (collection["matkhau"] ?? string.Empty).Trim();
            var xacnhanmatkhau = (collection["xacnhanmatkhau"] ?? string.Empty).Trim();

            if (String.IsNullOrEmpty(tenkh) || String.IsNullOrEmpty(email) || String.IsNullOrEmpty(sdt) || String.IsNullOrEmpty(diachi) || String.IsNullOrEmpty(matkhau) || String.IsNullOrEmpty(xacnhanmatkhau))
            {
                ViewBag.ErrorMessage = "Vui lòng điền đầy đủ thông tin.";
                return View();
            }

            if (string.Equals(tenkh, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.ErrorMessage = "Tên đăng nhập này không được phép sử dụng.";
                return View();
            }

            if (matkhau != xacnhanmatkhau)
            {
                ViewBag.ErrorMessage = "Mật khẩu và xác nhận mật khẩu không khớp.";
                return View();
            }

            var existsUser = db.KhachHangs.Any(k => k.TenKH == tenkh);
            if (existsUser)
            {
                ViewBag.ErrorMessage = "Tên đăng nhập đã tồn tại.";
                return View();
            }

            var existsEmail = db.KhachHangs.Any(k => k.Email == email);
            if (existsEmail)
            {
                ViewBag.ErrorMessage = "Email đã được sử dụng.";
                return View();
            }

            var existsPhone = db.KhachHangs.Any(k => k.SDT == sdt);
            if (existsPhone)
            {
                ViewBag.ErrorMessage = "Số điện thoại đã được sử dụng.";
                return View();
            }

            try
            {
                KhachHang khachHang = new KhachHang
                {
                    TenKH = tenkh,
                    Email = email,
                    SDT = sdt,
                    DiaChi = diachi,
                    MatKhauHash = matkhau,
                    NgayTao = DateTime.Now,
                    MaVT = 2,
                    TrangThai = true
                };

                db.KhachHangs.InsertOnSubmit(khachHang);
                db.SubmitChanges();

                TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Dangnhap");
            }
            catch
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra khi đăng ký. Vui lòng thử lại.";
                return View();
            }
        }
        public ActionResult DangXuat()
        {
            Session.Clear();
            TempData["SuccessMessage"] = "Đăng xuất thành công!";
            return RedirectToAction("Index", "Home");
        }
    }
}