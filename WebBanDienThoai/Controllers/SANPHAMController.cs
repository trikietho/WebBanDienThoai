using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models;
namespace WebBanDienThoai.Controllers
{
    public class SANPHAMController : Controller
    {
        // GET: SANPHAM
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }
        public ActionResult ChiTiet(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("Index", "Home");
            }

            var sanPham = (from sp in db.SanPhams
                           join dm in db.DanhMucs on sp.MaDM equals dm.MaDM
                           join ncc in db.NhaCungCaps on sp.MaNCC equals ncc.MaNCC into nccGroup
                           from ncc in nccGroup.DefaultIfEmpty()
                           join km in db.KhuyenMais on sp.MaKM equals km.MaKM into kmGroup
                           from km in kmGroup.DefaultIfEmpty()
                           where sp.MaSP == id.Value && sp.TrangThai == true
                           select new DataSanPham
                           {
                               MaSP = sp.MaSP,
                               TenSP = sp.TenSP,
                               GiaBan = (decimal)sp.GiaBan,
                               MoTa = sp.MoTa,
                               TenKM = km != null ? km.TenKM : null,
                               PhanTramGiam = km != null ? km.PhanTramGiam : null,
                               GiamTrucTiep = km != null ? (decimal?)km.GiamTrucTiep : null,
                               TenNCC = ncc != null ? ncc.TenNCC : null,
                               TenDM = dm.TenDM,
                               ManHinh = sp.ManHinh,
                               HeDieuHanh = sp.HeDieuHanh,
                               CPU = sp.CPU,
                               RAM = sp.RAM,
                               ROM = sp.ROM,
                               CameraTruoc = sp.CameraTruoc,
                               CameraSau = sp.CameraSau,
                               Pin = sp.Pin,
                               SIM = sp.SIM,
                               AnhChinh = db.HinhAnhSPs
                                   .Where(h => h.MaSP == sp.MaSP && h.LaAnhChinh == true)
                                   .Select(h => h.URLHinh)
                                   .FirstOrDefault(),
                               DanhSachHinh = db.HinhAnhSPs
                                   .Where(h => h.MaSP == sp.MaSP)
                                   .Select(h => h.URLHinh)
                                   .ToList()
                           }).FirstOrDefault();

            if (sanPham == null)
            {
                return HttpNotFound();
            }

            var danhGiaList = (from dg in db.DanhGias
                               join kh in db.KhachHangs on dg.MaKH equals kh.MaKH
                               where dg.MaSP == id.Value && dg.TrangThai == true
                               orderby dg.NgayDanhGia descending
                               select new DanhGiaSanPhamViewModel
                               {
                                   TenKhachHang = kh.TenKH,
                                   Sao = dg.Sao ?? 0,
                                   NoiDung = dg.NoiDung,
                                   NgayDanhGia = dg.NgayDanhGia
                               }).ToList();

            ViewBag.DanhGiaList = danhGiaList;
            ViewBag.TrungBinhSao = danhGiaList.Any() ? Math.Round(danhGiaList.Average(x => x.Sao), 1) : 0;

            return View(sanPham);
        }
        public ActionResult ThuongHieu(string tenHang)
        {
            // Lấy danh sách sản phẩm theo tên hãng
            var sanPhams = (



                            from sp in db.SanPhams
                            join dm in db.DanhMucs on sp.MaDM equals dm.MaDM
                            join ncc in db.NhaCungCaps on sp.MaNCC equals ncc.MaNCC into nccGroup
                            from ncc in nccGroup.DefaultIfEmpty()
                            join km in db.KhuyenMais on sp.MaKM equals km.MaKM into kmGroup
                            from km in kmGroup.DefaultIfEmpty()
                            where dm.TenDM.ToLower() == tenHang.ToLower() && sp.TrangThai == true
                            orderby sp.NgayNhap descending
                            select new DataSanPham
                            {
                                // Map các trường tương tự như trong ChiTiet
                                MaSP = sp.MaSP,
                                TenSP = sp.TenSP,
                                GiaBan = (decimal)sp.GiaBan,
                                MoTa = sp.MoTa,
                                TenKM = km != null ? km.TenKM : null,
                                PhanTramGiam = km != null ? km.PhanTramGiam : null,
                                GiamTrucTiep = km != null ? (decimal?)km.GiamTrucTiep : null,
                                TenNCC = ncc != null ? ncc.TenNCC : null,
                                TenDM = dm.TenDM,
                                ManHinh = sp.ManHinh,
                                HeDieuHanh = sp.HeDieuHanh,
                                CPU = sp.CPU,
                                RAM = sp.RAM,
                                ROM = sp.ROM,
                                CameraTruoc = sp.CameraTruoc,
                                CameraSau = sp.CameraSau,
                                Pin = sp.Pin,
                                SIM = sp.SIM,
                                AnhChinh = db.HinhAnhSPs
                                             .Where(h => h.MaSP == sp.MaSP && h.LaAnhChinh == true)
                                             .Select(h => h.URLHinh)
                                             .FirstOrDefault(),
                                DanhSachHinh = db.HinhAnhSPs
                                             .Where(h => h.MaSP == sp.MaSP)
                                             .Select(h => h.URLHinh)
                                             .ToList()
                            }).ToList();

            ViewBag.TenHang = tenHang; // Truyền tên hãng sang view
            return View(sanPhams);
        }
        public ActionResult DanhGiaSanPham(int maDH)
        {
            // Check if user is logged in
            if (Session["MaNguoiDung"] == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập để đánh giá sản phẩm.";
                return RedirectToAction("Dangnhap", "DangNhap");
            }

            var khachHang = Session["MaNguoiDung"] as KhachHang;
            var donHang = db.DonHangs.FirstOrDefault(d => d.MaDH == maDH && d.MaKH == khachHang.MaKH);
            if (donHang == null)
            {
                return HttpNotFound();
            }

            var mocDanhGia = donHang.NgayDat ?? DateTime.MinValue;

            var chiTiet = (from ct in db.ChiTietDonHangs
                           where ct.MaDH == maDH
                           select new ChiTietDonHangViewModel
                           {
                               tMaSP = ct.MaSP,
                               tTenSP = db.SanPhams.FirstOrDefault(sp => sp.MaSP == ct.MaSP).TenSP,
                               tSoLuong = ct.SoLuong ?? 0,
                               tDonGia = ct.DonGia ?? 0m,
                               tThanhTien = ct.ThanhTien ?? 0m,
                               tHinhAnh = db.HinhAnhSPs
                                   .Where(h => h.MaSP == ct.MaSP && h.LaAnhChinh == true)
                                   .Select(h => h.URLHinh)
                                   .FirstOrDefault() ?? "no-image.jpg",
                                DaDanhGia = db.DanhGias.Any(dg =>
                                    dg.MaSP == ct.MaSP &&
                                    dg.MaKH == khachHang.MaKH &&
                                    dg.NgayDanhGia.HasValue &&
                                    dg.NgayDanhGia.Value >= mocDanhGia)
                           }).ToList();

            if (!chiTiet.Any())
            {
                return HttpNotFound();
            }

            ViewBag.MaDH = maDH;
            return View(chiTiet);
        }


        // Thêm action này vào SANPHAMController
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiDanhGia(int maDH, int maSP, int sao, string noiDung)
        {
            try
            {
                // Check session
                if (Session["MaNguoiDung"] == null)
                {
                    TempData["Error"] = "Vui lòng đăng nhập để đánh giá sản phẩm.";
                    return RedirectToAction("Dangnhap", "DangNhap");
                }

                var khachHang = Session["MaNguoiDung"] as KhachHang;
                var donHang = db.DonHangs.FirstOrDefault(d => d.MaDH == maDH && d.MaKH == khachHang.MaKH);
                if (donHang == null)
                {
                    TempData["Error"] = "Không tìm thấy đơn hàng hợp lệ để đánh giá.";
                    return RedirectToAction("Index", "DonHang");
                }

                var coSanPhamTrongDon = db.ChiTietDonHangs.Any(ct => ct.MaDH == maDH && ct.MaSP == maSP);
                if (!coSanPhamTrongDon)
                {
                    TempData["Error"] = "Sản phẩm không thuộc đơn hàng này.";
                    return RedirectToAction("DanhGiaSanPham", new { maDH = maDH });
                }

                // Validate rating (1-5 stars)
                if (sao < 1 || sao > 5)
                {
                    TempData["Error"] = "Vui lòng chọn số sao từ 1 đến 5";
                    return RedirectToAction("DanhGiaSanPham", new { maDH = maDH });
                }

                var mocDanhGia = donHang.NgayDat ?? DateTime.MinValue;

                // Check if review already exists
                var existingReview = db.DanhGias.FirstOrDefault(dg =>
                    dg.MaSP == maSP &&
                    dg.MaKH == khachHang.MaKH &&
                    dg.NgayDanhGia.HasValue &&
                    dg.NgayDanhGia.Value >= mocDanhGia);

                if (existingReview != null)
                {
                    TempData["Error"] = "Bạn đã đánh giá sản phẩm này cho đơn hàng này rồi!";
                    return RedirectToAction("DanhGiaSanPham", new { maDH = maDH });
                }

                // Create new review
                var danhGia = new DanhGia
                {
                    MaSP = maSP,
                    MaKH = khachHang.MaKH,
                    Sao = sao,
                    NoiDung = noiDung,
                    NgayDanhGia = DateTime.Now,
                    TrangThai = true
                };

                db.DanhGias.InsertOnSubmit(danhGia);
                db.SubmitChanges();

                TempData["Success"] = "Cảm ơn bạn đã đánh giá sản phẩm!";
            }
            catch (Exception ex)
            {
                // Log the error
                System.Diagnostics.Debug.WriteLine($"Error submitting review: {ex.Message}");
                TempData["Error"] = "Có lỗi xảy ra khi gửi đánh giá. Vui lòng thử lại.";
            }

            return RedirectToAction("DanhGiaSanPham", new { maDH = maDH });
        }
    }
}

        /*     public ActionResult GuiDanhGia(int maDH, int maSP, int sao, string noiDung)
             {
                 var khachHang = Session["MaNguoiDung"] as KhachHang;
                 var danhGiaCu = db.DanhGias.FirstOrDefault(dg => dg.MaSP == maSP && dg.MaKH == khachHang.MaKH);
                 if (danhGiaCu != null)
                 {
                     TempData["Error"] = "Bạn đã đánh giá sản phẩm này rồi!";
                     return RedirectToAction("ChiTietDonHang", "ChiTietDonHang", new { id = maDH });
                 }
                 var danhGia = new DanhGia
                 {
                     MaSP = maSP,
                     MaKH = (Session["MaNguoiDung"] as KhachHang).MaKH,
                     Sao = sao,
                     NoiDung = noiDung?? "",
                     NgayDanhGia = DateTime.Now,
                     TrangThai = true
                 };

                 db.DanhGias.InsertOnSubmit(danhGia);
                 db.SubmitChanges();
                 return RedirectToAction("ChiTietDonHang", "ChiTietDonHang", new { id = maDH });
             }
        */
    
    
