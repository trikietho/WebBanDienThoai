using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models;

namespace WebBanDienThoai.Controllers
{
    public class HomeController : Controller
    {
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);
        private List<SanPham> GetSp(int count)
        {
            // Thiết lập LoadOptions để load dữ liệu liên quan
            DataLoadOptions options = new DataLoadOptions();
            options.LoadWith<SanPham>(sp => sp.HinhAnhSPs);
            options.LoadWith<SanPham>(sp => sp.KhuyenMai);
            db.LoadOptions = options;

            return db.SanPhams
                .Where(sp => sp.TrangThai == true)
                .OrderBy(sp => sp.NgayNhap)
                .Take(count)
                .ToList();
        }
        public ActionResult Index(string keyword, string tenHang, decimal? giaTu, decimal? giaDen, string sapXep)
        {
            var query = from sp in db.SanPhams
                        join dm in db.DanhMucs on sp.MaDM equals dm.MaDM
                        join ncc in db.NhaCungCaps on sp.MaNCC equals ncc.MaNCC into nccGroup
                        from ncc in nccGroup.DefaultIfEmpty()
                        join km in db.KhuyenMais on sp.MaKM equals km.MaKM into kmGroup
                        from km in kmGroup.DefaultIfEmpty()
                        where sp.TrangThai == true
                        select new { sp, dm, ncc, km };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x => x.sp.TenSP.Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(tenHang))
            {
                query = query.Where(x => x.dm.TenDM == tenHang);
            }

            if (giaTu.HasValue)
            {
                query = query.Where(x => x.sp.GiaBan >= giaTu.Value);
            }

            if (giaDen.HasValue)
            {
                query = query.Where(x => x.sp.GiaBan <= giaDen.Value);
            }

            switch ((sapXep ?? string.Empty).ToLower())
            {
                case "gia-tang":
                    query = query.OrderBy(x => x.sp.GiaBan);
                    break;
                case "gia-giam":
                    query = query.OrderByDescending(x => x.sp.GiaBan);
                    break;
                case "ten-az":
                    query = query.OrderBy(x => x.sp.TenSP);
                    break;
                default:
                    query = query.OrderByDescending(x => x.sp.NgayNhap);
                    break;
            }

            var sanPhamViewModels = query
                .Select(x => new DataSanPham
                {
                    MaSP = x.sp.MaSP,
                    TenSP = x.sp.TenSP,
                    GiaBan = (decimal)x.sp.GiaBan,
                    MoTa = x.sp.MoTa,
                    TenKM = x.km != null ? x.km.TenKM : null,
                    PhanTramGiam = x.km != null ? x.km.PhanTramGiam : null,
                    GiamTrucTiep = x.km != null ? (decimal?)x.km.GiamTrucTiep : null,
                    TenNCC = x.ncc != null ? x.ncc.TenNCC : null,
                    TenDM = x.dm.TenDM,
                    ManHinh = x.sp.ManHinh,
                    HeDieuHanh = x.sp.HeDieuHanh,
                    CPU = x.sp.CPU,
                    RAM = x.sp.RAM,
                    ROM = x.sp.ROM,
                    CameraTruoc = x.sp.CameraTruoc,
                    CameraSau = x.sp.CameraSau,
                    Pin = x.sp.Pin,
                    SIM = x.sp.SIM,
                    AnhChinh = db.HinhAnhSPs
                        .Where(h => h.MaSP == x.sp.MaSP && h.LaAnhChinh == true)
                        .Select(h => h.URLHinh)
                        .FirstOrDefault(),
                    DanhSachHinh = db.HinhAnhSPs
                        .Where(h => h.MaSP == x.sp.MaSP)
                        .Select(h => h.URLHinh)
                        .ToList()
                })
                .Take(40)
                .ToList();

            ViewBag.DanhSachHang = db.DanhMucs
                .OrderBy(d => d.TenDM)
                .Select(d => d.TenDM)
                .Distinct()
                .ToList();

            ViewBag.Keyword = keyword;
            ViewBag.TenHang = tenHang;
            ViewBag.GiaTu = giaTu;
            ViewBag.GiaDen = giaDen;
            ViewBag.SapXep = sapXep;

            return View(sanPhamViewModels);
        }
    }
}