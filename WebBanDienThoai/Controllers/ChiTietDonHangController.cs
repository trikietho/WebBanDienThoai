using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models; // Assuming you have a Models namespace for your application
namespace WebBanDienThoai.Controllers
{
    public class ChiTietDonHangController : Controller
    {
        // GET: ChiTietDonHang
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);
        public ActionResult ChiTietDonHang(int id)
        {
            var donHang = db.DonHangs.SingleOrDefault(dh => dh.MaDH == id);
            if (donHang == null)
            {
                return HttpNotFound();
            }

            // Lấy danh sách sản phẩm trong đơn hàng
            var chiTiet = (from ct in db.ChiTietDonHangs
                           join sp in db.SanPhams on ct.MaSP equals sp.MaSP
                           join ha in db.HinhAnhSPs on sp.MaSP equals ha.MaSP into haGroup
                           from ha in haGroup.DefaultIfEmpty()
                           where ct.MaDH == id && ha.LaAnhChinh == true
                           select new ChiTietDonHangViewModel
                           {
                               tMaSP = ct.MaSP,
                               tTenSP = sp.TenSP,
                               tSoLuong = (int)ct.SoLuong,
                               tDonGia = (decimal)ct.DonGia,
                               tThanhTien = (decimal)ct.ThanhTien,
                               tHinhAnh = ha != null ? ha.URLHinh : "no-image.jpg"
                           }).ToList();

            // Kiểm tra đã thanh toán chưa
            ViewBag.DaThanhToan = db.ThanhToans.Any(tt => tt.MaDH == id && tt.TrangThai == "Thành công");

            return View(new DonHangViewModel
            {
                DonHang = donHang,
                ChiTiet = chiTiet
            });
        }
    }
}