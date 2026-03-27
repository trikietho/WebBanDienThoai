using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models;

namespace WebBanDienThoai.Controllers
{
    public class TimKiemController : Controller
    {
        // GET: TimKiem
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);
        // Action hiển thị kết quả tìm kiếm
        public ActionResult TimKiemSanPham(string keyword)
        {
            var results = (from sp in db.SanPhams
                           join dm in db.DanhMucs on sp.MaDM equals dm.MaDM
                           join ncc in db.NhaCungCaps on sp.MaNCC equals ncc.MaNCC into nccGroup
                           from ncc in nccGroup.DefaultIfEmpty()
                           join km in db.KhuyenMais on sp.MaKM equals km.MaKM into kmGroup
                           from km in kmGroup.DefaultIfEmpty()
                           where sp.TrangThai == true && sp.TenSP.ToLower().Contains(keyword.ToLower())
                           let anhChinh = db.HinhAnhSPs.FirstOrDefault(h => h.MaSP == sp.MaSP && h.LaAnhChinh == true)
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
                               AnhChinh = anhChinh != null ? anhChinh.URLHinh : "no-image.jpg",
                               DanhSachHinh = db.HinhAnhSPs
                                   .Where(h => h.MaSP == sp.MaSP)
                                   .Select(h => h.URLHinh)
                                   .ToList()
                           }).ToList();

            ViewBag.Keyword = keyword;
            return View(results);
        }
    }

}