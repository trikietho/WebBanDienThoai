using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models;

namespace WebBanDienThoai.Controllers
{
    public class GioHangController : Controller
    {
        private readonly DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);

        private List<iGioHang> LayGioHang()
        {
            if (Session["GioHang"] is List<iGioHang> gioHang)
            {
                return gioHang;
            }

            gioHang = new List<iGioHang>();
            Session["GioHang"] = gioHang;
            return gioHang;
        }

        [HttpPost]
        public ActionResult ThemGioHang(int maSP, int soLuong)
        {
            try
            {
                var lstGioHang = LayGioHang();
                
                var sanPham = db.SanPhams.SingleOrDefault(sp => sp.MaSP == maSP);
                if (sanPham == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                    }

                    return RedirectToAction("Index", "Home");
                }

                var spGioHang = lstGioHang.FirstOrDefault(g => g.sMaSP == maSP);
                if (spGioHang != null)
                {
                    spGioHang.sSoLuong += soLuong;
                }
                else
                {
                    spGioHang = new iGioHang(maSP) { sSoLuong = soLuong };
                    lstGioHang.Add(spGioHang);
                }

                Session["GioHang"] = lstGioHang;
                
                int tongSoLuong = lstGioHang.Sum(item => item.sSoLuong);
                Session["TongSoLuong"] = tongSoLuong;

                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = true, cartCount = tongSoLuong, message = "Thêm vào giỏ hàng thành công!" });
                }

                return RedirectToAction("GioHang");
            }
            catch
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Có lỗi xảy ra khi thêm vào giỏ hàng!" });
                }

                return RedirectToAction("GioHang");
            }
        }

        [HttpGet]
        public ActionResult ThemGiohang(int sMaSP, string strURL)
        {
            var lstGioHang = LayGioHang();

            var sanPham = db.SanPhams.SingleOrDefault(sp => sp.MaSP == sMaSP);
            if (sanPham == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var spGioHang = lstGioHang.FirstOrDefault(g => g.sMaSP == sMaSP);
            if (spGioHang != null)
            {
                spGioHang.sSoLuong += 1;
            }
            else
            {
                spGioHang = new iGioHang(sMaSP) { sSoLuong = 1 };
                lstGioHang.Add(spGioHang);
            }

            Session["GioHang"] = lstGioHang;
            Session["TongSoLuong"] = lstGioHang.Sum(item => item.sSoLuong);

            if (!string.IsNullOrWhiteSpace(strURL) && Url.IsLocalUrl(strURL))
            {
                return Redirect(strURL);
            }

            return RedirectToAction("Giohang");
        }

        public ActionResult MuaNgay(int sMaSP)
        {
            if (Session["MaNguoiDung"] == null)
            {
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            Session["GioHang"] = new List<iGioHang>();
            var lstGiohang = LayGioHang();
            var sanpham = new iGioHang(sMaSP) { sSoLuong = 1 };
            lstGiohang.Add(sanpham);

            return RedirectToAction("DatHang", "GioHang");
        }

        public int TongSoLuong()
        {
            if (Session["GioHang"] is List<iGioHang> lstGiohang)
            {
                return lstGiohang.Sum(n => n.sSoLuong);
            }
            return 0;
        }

        private decimal TongTien()
        {
            if (Session["GioHang"] is List<iGioHang> lstGiohang)
            {
                return lstGiohang.Sum(n => n.sThanhTien);
            }
            return 0;
        }

        public ActionResult Giohang()
        {
            var lstGiohang = LayGioHang();
            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return View(lstGiohang);
        }

        public ActionResult Giohangpartial()
        {
            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return PartialView();
        }

        public ActionResult XoaGiohang(int sMaSP)
        {
            var lstGiohang = LayGioHang();
            var sanpham = lstGiohang.SingleOrDefault(n => n.sMaSP == sMaSP);
            if (sanpham != null)
            {
                lstGiohang.RemoveAll(n => n.sMaSP == sMaSP);
            }
            
            return lstGiohang.Count == 0 
                ? RedirectToAction("Index", "Home") 
                : RedirectToAction("Giohang");
        }

        public ActionResult CapNhatGiohang(int iMaSp, FormCollection f)
        {
            var lstGiohang = LayGioHang();
            var sanpham = lstGiohang.SingleOrDefault(n => n.sMaSP == iMaSp);
            if (sanpham != null && int.TryParse(f["txtSoluong"], out int soLuong))
            {
                sanpham.sSoLuong = soLuong;
            }
            return RedirectToAction("Giohang");
        }

        public ActionResult XoaTatCaGiohang()
        {
            LayGioHang().Clear();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult DatHang()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Dathang()
        {
            if (Session["MaNguoiDung"] == null)
            {
                return RedirectToAction("Dangnhap", "DangNhap");
            }
            
            var lstGiohang = LayGioHang();
            if (lstGiohang.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            ViewBag.TongCong = TongTien() + 20000;
            return View(lstGiohang);
        }

        [HttpPost]
        public ActionResult DatHang(FormCollection collection)
        {
            if (Session["MaNguoiDung"] is KhachHang kh)
            {
                var lstGiohang = LayGioHang();
                var donHang = new DonHang
                {
                    MaKH = kh.MaKH,
                    NgayDat = DateTime.Now,
                    TongTien = TongTien() + 20000,
                    PhiVanChuyen = 20000,
                    DiaChiGiaoHang = collection["DiaChiGiaoHang"],
                    SDTNhanHang = collection["SDTNhanHang"],
                    TrangThai = "Chờ xác nhận",
                    GhiChu = collection["GhiChu"]
                };

                db.DonHangs.InsertOnSubmit(donHang);
                db.SubmitChanges();

                foreach (var item in lstGiohang)
                {
                    var chiTiet = new ChiTietDonHang
                    {
                        MaDH = donHang.MaDH,
                        MaSP = item.sMaSP,
                        SoLuong = item.sSoLuong,
                        DonGia = item.sGiaBan,
                        ThanhTien = item.sThanhTien
                    };
                    
                    db.ChiTietDonHangs.InsertOnSubmit(chiTiet);
                    
                    var sanPham = db.SanPhams.Single(sp => sp.MaSP == item.sMaSP);
                    sanPham.SoLuongTon -= item.sSoLuong;
                }
                
                db.SubmitChanges();
                return RedirectToAction("ThanhToan", "ThanhToan", new { maDH = donHang.MaDH });
            }

            return RedirectToAction("Dangnhap", "DangNhap");
        }

        public ActionResult XacNhanDonHang()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CapNhatGioHang(string sMaSP, int sSoLuong)
        {
            if (Session["GioHang"] is List<iGioHang> lstGiohang)
            {
                int maSP;
                if (!int.TryParse(sMaSP, out maSP))
                {
                    return RedirectToAction("Giohang");
                }

                var itemToUpdate = lstGiohang.FirstOrDefault(n => n.sMaSP == maSP);
                if (itemToUpdate != null)
                {
                    itemToUpdate.sSoLuong = sSoLuong;
                }
                Session["GioHang"] = lstGiohang;
            }
            
            return RedirectToAction("Giohang");
        }
    }
}