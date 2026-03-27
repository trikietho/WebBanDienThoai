using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models; // Assuming you have a Models namespace for your application
namespace WebBanDienThoai.Controllers
{
    public class ThanhToanController : Controller
    {
        // GET: ThanhToan
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);
      

            public ActionResult ThanhToan(int maDH)
            {
                var donHang = db.DonHangs.FirstOrDefault(dh => dh.MaDH == maDH);
                if (donHang == null) return HttpNotFound();

                ViewBag.MaDH = maDH;
                ViewBag.TongTien = donHang.TongTien + donHang.PhiVanChuyen;
                return View();
            }

            [HttpPost]
            public ActionResult XuLyThanhToan(int maDH, string phuongThuc)
            {
                // 1. Lưu thông tin thanh toán
                var thanhToan = new ThanhToan
                {
                    MaDH = maDH,
                    PhuongThuc = phuongThuc,
                    SoTien = (decimal)db.DonHangs.First(dh => dh.MaDH == maDH).TongTien,
                    TrangThai = "Thành công",
                    NgayTT = DateTime.Now,
                    MaGiaoDich = Guid.NewGuid().ToString()
                };
                db.ThanhToans.InsertOnSubmit(thanhToan);

                // 2. Cập nhật trạng thái đơn hàng
                var donHang = db.DonHangs.First(dh => dh.MaDH == maDH);
                donHang.TrangThai = "Đã thanh toán";
                db.SubmitChanges();
            Session["GioHang"] = null;
            // 3. Chuyển đến trang đánh giá
            return RedirectToAction("DanhGiaSanPham", "SANPHAM", new { maDH = maDH });
        }
        }
    }
