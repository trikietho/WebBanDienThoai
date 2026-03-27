using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDienThoai.Models;
namespace WebBanDienThoai.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
     
        DataClasses1DataContext db = new DataClasses1DataContext(DbConnectionFactory.ConnectionString);

        public ActionResult QuanLyKhachHang()
        {
            var khachHangs = db.KhachHangs.ToList();
            return View(khachHangs);
        }

        // GET: Admin/KhachHang/Create
        public ActionResult ThemKhachHang()
        {
            ViewBag.MaVT = new SelectList(db.VaiTros, "MaVT", "TenVT");
            return View();
        }

        // POST: Thêm khách hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemKhachHang(FormCollection collection)
        {
            try
            {
                var tenKH = (collection["TenKH"] ?? string.Empty).Trim();
                var email = (collection["Email"] ?? string.Empty).Trim();
                var sdt = (collection["SDT"] ?? string.Empty).Trim();
                var diaChi = (collection["DiaChi"] ?? string.Empty).Trim();
                var matKhau = (collection["MatKhauHash"] ?? string.Empty).Trim();
                var maVTText = (collection["MaVT"] ?? string.Empty).Trim();

                int maVT;
                if (string.IsNullOrWhiteSpace(tenKH) || string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(diaChi) ||
                    string.IsNullOrWhiteSpace(matKhau) || !int.TryParse(maVTText, out maVT))
                {
                    TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin hợp lệ.";
                    ViewBag.MaVT = new SelectList(db.VaiTros, "MaVT", "TenVT");
                    return View();
                }

                if (db.KhachHangs.Any(k => k.TenKH == tenKH))
                {
                    TempData["ErrorMessage"] = "Tên đăng nhập đã tồn tại.";
                    ViewBag.MaVT = new SelectList(db.VaiTros, "MaVT", "TenVT", maVT);
                    return View();
                }

                if (db.KhachHangs.Any(k => k.Email == email))
                {
                    TempData["ErrorMessage"] = "Email đã được sử dụng.";
                    ViewBag.MaVT = new SelectList(db.VaiTros, "MaVT", "TenVT", maVT);
                    return View();
                }

                if (db.KhachHangs.Any(k => k.SDT == sdt))
                {
                    TempData["ErrorMessage"] = "Số điện thoại đã được sử dụng.";
                    ViewBag.MaVT = new SelectList(db.VaiTros, "MaVT", "TenVT", maVT);
                    return View();
                }

                var khachHang = new KhachHang
                {
                    TenKH = tenKH,
                    Email = email,
                    SDT = sdt,
                    DiaChi = diaChi,
                    MatKhauHash = matKhau,
                    MaVT = maVT,
                    NgayTao = DateTime.Now,
                    TrangThai = true
                };

                db.KhachHangs.InsertOnSubmit(khachHang);
                db.SubmitChanges();
                TempData["SuccessMessage"] = "Thêm khách hàng thành công!";
                return RedirectToAction("QuanLyKhachHang");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi thêm khách hàng: " + ex.Message;
                ViewBag.MaVT = new SelectList(db.VaiTros, "MaVT", "TenVT");
                return View();
            }
        }

        // GET: Admin/KhachHang/Edit/5
        public ActionResult SuaKhachHang(int id)
        {
            var khachHang = db.KhachHangs.FirstOrDefault(k => k.MaKH == id);
            if (khachHang == null)
            {
                return HttpNotFound();
            }

            ViewBag.MaVT = new SelectList(db.VaiTros, "MaVT", "TenVT", khachHang.MaVT);
            return View(khachHang);
        }

        // POST: Sửa khách hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaKhachHang(int id, FormCollection collection)
        {
            try
            {
                var khachHang = db.KhachHangs.FirstOrDefault(k => k.MaKH == id);
                if (khachHang == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy khách hàng cần cập nhật.";
                    return RedirectToAction("QuanLyKhachHang");
                }

                var tenKH = (collection["TenKH"] ?? string.Empty).Trim();
                var email = (collection["Email"] ?? string.Empty).Trim();
                var sdt = (collection["SDT"] ?? string.Empty).Trim();
                var diaChi = (collection["DiaChi"] ?? string.Empty).Trim();
                var maVTText = (collection["MaVT"] ?? string.Empty).Trim();
                var trangThaiText = (collection["TrangThai"] ?? "true").Trim();

                int maVT;
                if (string.IsNullOrWhiteSpace(tenKH) || string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(diaChi) ||
                    !int.TryParse(maVTText, out maVT))
                {
                    TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin hợp lệ.";
                    return RedirectToAction("SuaKhachHang", new { id = id });
                }

                if (db.KhachHangs.Any(k => k.MaKH != id && k.TenKH == tenKH))
                {
                    TempData["ErrorMessage"] = "Tên đăng nhập đã tồn tại.";
                    return RedirectToAction("SuaKhachHang", new { id = id });
                }

                if (db.KhachHangs.Any(k => k.MaKH != id && k.Email == email))
                {
                    TempData["ErrorMessage"] = "Email đã được sử dụng.";
                    return RedirectToAction("SuaKhachHang", new { id = id });
                }

                if (db.KhachHangs.Any(k => k.MaKH != id && k.SDT == sdt))
                {
                    TempData["ErrorMessage"] = "Số điện thoại đã được sử dụng.";
                    return RedirectToAction("SuaKhachHang", new { id = id });
                }

                var trangThaiMoi = trangThaiText == "true";
                var isTargetAdmin = khachHang.MaVT == 1;
                var activeAdminCount = db.KhachHangs.Count(k => k.MaVT == 1 && k.TrangThai == true);

                if (isTargetAdmin && activeAdminCount <= 1 && (!trangThaiMoi || maVT != 1))
                {
                    TempData["ErrorMessage"] = "Không thể vô hiệu hóa hoặc hạ quyền admin cuối cùng.";
                    return RedirectToAction("SuaKhachHang", new { id = id });
                }

                khachHang.TenKH = tenKH;
                khachHang.Email = email;
                khachHang.SDT = sdt;
                khachHang.DiaChi = diaChi;
                khachHang.MaVT = maVT;
                khachHang.TrangThai = trangThaiMoi;

                db.SubmitChanges();
                TempData["SuccessMessage"] = "Cập nhật khách hàng thành công!";
                return RedirectToAction("QuanLyKhachHang");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật khách hàng: " + ex.Message;
                return RedirectToAction("SuaKhachHang", new { id = id });
            }
        }

        // GET: Admin/KhachHang/Delete/5
        public ActionResult XoaKhachHang(int id)
        {
            var khachHang = db.KhachHangs.FirstOrDefault(k => k.MaKH == id);
            if (khachHang == null)
            {
                return HttpNotFound();
            }
            return View(khachHang);
        }

        // POST: Xóa khách hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XoaKhachHang(int id, FormCollection collection)
        {
            try
            {
                var khachHang = db.KhachHangs.FirstOrDefault(k => k.MaKH == id);
                if (khachHang == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy khách hàng cần vô hiệu hóa.";
                    return RedirectToAction("QuanLyKhachHang");
                }

                var activeAdminCount = db.KhachHangs.Count(k => k.MaVT == 1 && k.TrangThai == true);
                if (khachHang.MaVT == 1 && khachHang.TrangThai == true && activeAdminCount <= 1)
                {
                    TempData["ErrorMessage"] = "Không thể vô hiệu hóa admin cuối cùng.";
                    return RedirectToAction("XoaKhachHang", new { id = id });
                }

                // Xóa mềm (cập nhật trạng thái)
                khachHang.TrangThai = false;
                db.SubmitChanges();

                TempData["SuccessMessage"] = "Vô hiệu hóa khách hàng thành công!";
                return RedirectToAction("QuanLyKhachHang");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi vô hiệu hóa khách hàng: " + ex.Message;
                return RedirectToAction("XoaKhachHang", new { id = id });
                }
        }
        public ActionResult NhaCungcap()
        {
            var nhaCungCaps = db.NhaCungCaps.ToList();
            return View(nhaCungCaps);
        }
        public ActionResult ThemNhaCungcap()
        {
            return View();
        }

        // POST: Thêm nhà cung cấp
        [HttpPost]
        public ActionResult ThemNhaCungcap(FormCollection collection)
        {
          
                var nhaCungCap = new NhaCungCap
                {
                    TenNCC = collection["TenNCC"],
                    DiaChi = collection["DiaChi"],
                    SDT = collection["SDT"],
                    Email = collection["Email"],
                    Website = collection["Website"]
                };

                db.NhaCungCaps.InsertOnSubmit(nhaCungCap);
                db.SubmitChanges();
                TempData["SuccessMessage"] = "Thêm nhà cung cấp thành công!";
                return RedirectToAction("NhaCungcap");
                    
        }
        public ActionResult SuaNhaCungcap (int id)
        {
            var nhaCungCap = db.NhaCungCaps.FirstOrDefault(n => n.MaNCC == id);
            if (nhaCungCap == null)
            {
                return HttpNotFound();
            }
            return View(nhaCungCap);
        }

        // POST: Sửa nhà cung cấp
        [HttpPost]
        public ActionResult SuaNhaCungcap(int id, FormCollection collection)
        {
             
                var nhaCungCap = db.NhaCungCaps.FirstOrDefault(n => n.MaNCC == id);
                if (nhaCungCap != null)
                {
                    nhaCungCap.TenNCC = collection["TenNCC"];
                    nhaCungCap.DiaChi = collection["DiaChi"];
                    nhaCungCap.SDT = collection["SDT"];
                    nhaCungCap.Email = collection["Email"];
                    nhaCungCap.Website = collection["Website"];

                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Cập nhật nhà cung cấp thành công!";
                }
                return RedirectToAction("NhaCungcap");
              
        }

        public ActionResult XoaNhaCungcap(int id)
        {
            var nhaCungCap = db.NhaCungCaps.FirstOrDefault(n => n.MaNCC == id);
            if (nhaCungCap == null)
            {
                return HttpNotFound();
            }
            return View(nhaCungCap);
        }

        // POST: Xóa nhà cung cấp
        [HttpPost, ActionName("XoaNhaCungcap")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var nhaCungCap = db.NhaCungCaps.FirstOrDefault(n => n.MaNCC == id);
                if (nhaCungCap != null)
                {
                    // Kiểm tra ràng buộc trước khi xóa
                    bool hasProducts = db.SanPhams.Any(p => p.MaNCC == id);
                    if (hasProducts)
                    {
                        TempData["ErrorMessage"] = "Không thể xóa nhà cung cấp vì có sản phẩm liên quan!";
                        return RedirectToAction("XoaNhaCungcap", new { id = id });
                    }

                    db.NhaCungCaps.DeleteOnSubmit(nhaCungCap);
                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Xóa nhà cung cấp thành công!";
                }
                return RedirectToAction("NhaCungcap");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa nhà cung cấp: " + ex.Message;
                return RedirectToAction("XoaNhaCungcap", new { id = id });
            }
        }

        public ActionResult Danhmuc()
        {
            var danhMucs = db.DanhMucs.ToList();
            ViewBag.DanhMucCha = new SelectList(danhMucs, "MaDM", "TenDM");
            return View(danhMucs);
        }

        // GET: Thêm danh mục
        public ActionResult ThemDanhmuc()
        {
            var danhMucs = db.DanhMucs.ToList();
            ViewBag.DanhMucCha = new SelectList(danhMucs, "MaDM", "TenDM");
            return View();
        }

        // POST: Thêm danh mục
        [HttpPost]
        public ActionResult ThemDanhmuc(FormCollection collection)
        {
            try
            {
                var danhMuc = new DanhMuc
                {
                    TenDM = collection["TenDM"],
                    MoTa = collection["MoTa"],
                    DanhMucCha = string.IsNullOrEmpty(collection["DanhMucCha"]) ? (int?)null : Convert.ToInt32(collection["DanhMucCha"])
                };

                db.DanhMucs.InsertOnSubmit(danhMuc);
                db.SubmitChanges();
                TempData["SuccessMessage"] = "Thêm danh mục thành công!";
                return RedirectToAction("Danhmuc");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm danh mục: " + ex.Message;
                var danhMucs = db.DanhMucs.ToList();
                ViewBag.DanhMucCha = new SelectList(danhMucs, "MaDM", "TenDM");
                return View();
            }
        }

        // GET: Sửa danh mục
        public ActionResult SuaDanhmuc(int id)
        {
            var danhMuc = db.DanhMucs.FirstOrDefault(d => d.MaDM == id);
            if (danhMuc == null)
            {
                return HttpNotFound();
            }

            var danhMucs = db.DanhMucs.Where(d => d.MaDM != id).ToList();
            ViewBag.DanhMucCha = new SelectList(danhMucs, "MaDM", "TenDM", danhMuc.DanhMucCha);
            return View(danhMuc);
        }

        // POST: Sửa danh mục
        [HttpPost]
        public ActionResult SuaDanhmuc(int id, FormCollection collection)
        {
            try
            {
                var danhMuc = db.DanhMucs.FirstOrDefault(d => d.MaDM == id);
                if (danhMuc != null)
                {
                    danhMuc.TenDM = collection["TenDM"];
                    danhMuc.MoTa = collection["MoTa"];
                    danhMuc.DanhMucCha = string.IsNullOrEmpty(collection["DanhMucCha"]) ? (int?)null : Convert.ToInt32(collection["DanhMucCha"]);

                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Cập nhật danh mục thành công!";
                }
                return RedirectToAction("Danhmuc");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi cập nhật danh mục: " + ex.Message;
                var danhMucs = db.DanhMucs.Where(d => d.MaDM != id).ToList();
                ViewBag.DanhMucCha = new SelectList(danhMucs, "MaDM", "TenDM");
                return View();
            }
        }

        // GET: Xóa danh mục
        public ActionResult XoaDanhmuc(int id)
        {
            var danhMuc = db.DanhMucs.FirstOrDefault(d => d.MaDM == id);
            if (danhMuc == null)
            {
                return HttpNotFound();
            }
            return View(danhMuc);
        }

        // POST: Xóa danh mục
        [HttpPost, ActionName("XoaDanhmuc")]
        public ActionResult XoaDanhmucConfirmed(int id)
        {
            try
            {
                var danhMuc = db.DanhMucs.FirstOrDefault(d => d.MaDM == id);
                if (danhMuc != null)
                {
                    // Kiểm tra có danh mục con không
                    bool hasChildCategories = db.DanhMucs.Any(d => d.DanhMucCha == id);
                    bool hasProducts = db.SanPhams.Any(p => p.MaDM == id);

                    if (hasChildCategories || hasProducts)
                    {
                        TempData["ErrorMessage"] = "Không thể xóa danh mục vì có danh mục con hoặc sản phẩm liên quan!";
                        return RedirectToAction("XoaDanhmuc", new { id = id });
                    }

                    db.DanhMucs.DeleteOnSubmit(danhMuc);
                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Xóa danh mục thành công!";
                }
                return RedirectToAction("Danhmuc");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa danh mục: " + ex.Message;
                return RedirectToAction("XoaDanhmuc", new { id = id });
            }

        }

        public ActionResult Khuyenmai()
        {
            var khuyenMais = db.KhuyenMais.ToList();
            return View(khuyenMais);
        }

        // GET: Thêm khuyến mãi
        public ActionResult ThemKhuyenmai()
        {
            ViewBag.MaNCC = new SelectList(db.NhaCungCaps, "MaNCC", "TenNCC");
            return View();
        }

        // POST: Thêm khuyến mãi
        [HttpPost]
        public ActionResult ThemKhuyenmai(FormCollection collection)
        {
            try
            {
                var khuyenMai = new KhuyenMai
                {
                    TenKM = collection["TenKM"],
                    MoTa = collection["MoTa"],
                    NgayBatDau = DateTime.Parse(collection["NgayBatDau"]),
                    NgayKetThuc = DateTime.Parse(collection["NgayKetThuc"]),
                    PhanTramGiam = string.IsNullOrEmpty(collection["PhanTramGiam"]) ? (int?)null : Convert.ToInt32(collection["PhanTramGiam"]),
                    GiamTrucTiep = string.IsNullOrEmpty(collection["GiamTrucTiep"]) ? (decimal?)null : Convert.ToDecimal(collection["GiamTrucTiep"]),
                    MaNCC = string.IsNullOrEmpty(collection["MaNCC"]) ? (int?)null : Convert.ToInt32(collection["MaNCC"])
                };

                db.KhuyenMais.InsertOnSubmit(khuyenMai);
                db.SubmitChanges();
                TempData["SuccessMessage"] = "Thêm khuyến mãi thành công!";
                return RedirectToAction("Khuyenmai");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm khuyến mãi: " + ex.Message;
                ViewBag.MaNCC = new SelectList(db.NhaCungCaps, "MaNCC", "TenNCC");
                return View();
            }
        }

        // GET: Sửa khuyến mãi
        public ActionResult SuaKhuyenmai(int id)
        {
            var khuyenMai = db.KhuyenMais.FirstOrDefault(k => k.MaKM == id);
            if (khuyenMai == null)
            {
                return HttpNotFound();
            }

            ViewBag.MaNCC = new SelectList(db.NhaCungCaps, "MaNCC", "TenNCC", khuyenMai.MaNCC);
            return View(khuyenMai);
        }

        // POST: Sửa khuyến mãi
        [HttpPost]
        public ActionResult SuaKhuyenmai(int id, FormCollection collection)
        {
            try
            {
                var khuyenMai = db.KhuyenMais.FirstOrDefault(k => k.MaKM == id);
                if (khuyenMai != null)
                {
                    khuyenMai.TenKM = collection["TenKM"];
                    khuyenMai.MoTa = collection["MoTa"];
                    khuyenMai.NgayBatDau = DateTime.Parse(collection["NgayBatDau"]);
                    khuyenMai.NgayKetThuc = DateTime.Parse(collection["NgayKetThuc"]);
                    khuyenMai.PhanTramGiam = string.IsNullOrEmpty(collection["PhanTramGiam"]) ? (int?)null : Convert.ToInt32(collection["PhanTramGiam"]);
                    khuyenMai.GiamTrucTiep = string.IsNullOrEmpty(collection["GiamTrucTiep"]) ? (decimal?)null : Convert.ToDecimal(collection["GiamTrucTiep"]);
                    khuyenMai.MaNCC = string.IsNullOrEmpty(collection["MaNCC"]) ? (int?)null : Convert.ToInt32(collection["MaNCC"]);

                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Cập nhật khuyến mãi thành công!";
                }
                return RedirectToAction("Khuyenmai");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi cập nhật khuyến mãi: " + ex.Message;
                ViewBag.MaNCC = new SelectList(db.NhaCungCaps, "MaNCC", "TenNCC");
                return View();
            }
        }

        // GET: Xóa khuyến mãi
        public ActionResult XoaKhuyenmai(int id)
        {
            var khuyenMai = db.KhuyenMais.FirstOrDefault(k => k.MaKM == id);
            if (khuyenMai == null)
            {
                return HttpNotFound();
            }
            return View(khuyenMai);
        }

        // POST: Xóa khuyến mãi
        [HttpPost, ActionName("XoaKhuyenmai")]
        public ActionResult XoaKhuyenmaiConfirmed(int id)
        {
            try
            {
                var khuyenMai = db.KhuyenMais.FirstOrDefault(k => k.MaKM == id);
                if (khuyenMai != null)
                {
                    // Kiểm tra ràng buộc trước khi xóa
                    bool hasProducts = db.SanPhams.Any(p => p.MaKM == id);
                    if (hasProducts)
                    {
                        TempData["ErrorMessage"] = "Không thể xóa khuyến mãi vì có sản phẩm đang áp dụng!";
                        return RedirectToAction("XoaKhuyenmai", new { id = id });
                    }

                    db.KhuyenMais.DeleteOnSubmit(khuyenMai);
                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Xóa khuyến mãi thành công!";
                }
                return RedirectToAction("Khuyenmai");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa khuyến mãi: " + ex.Message;
                return RedirectToAction("XoaKhuyenmai", new { id = id });
            }
        }
        /* San Pham */
        public ActionResult Sanpham()
        {
            var sanPhams = db.SanPhams.ToList();
            return View(sanPhams);
        }

        // GET: Thêm sản phẩm
        public ActionResult ThemSanpham()
        {
            LoadDropdownLists();
            return View();
        }

        // POST: Thêm sản phẩm
        [HttpPost]
        public ActionResult ThemSanpham(FormCollection collection)
        {
            try
            {
                var sanPham = new SanPham
                {
                    TenSP = collection["TenSP"],
                    MaDM = Convert.ToInt32(collection["MaDM"]),
                    MaNCC = string.IsNullOrEmpty(collection["MaNCC"]) ? (int?)null : Convert.ToInt32(collection["MaNCC"]),
                    GiaBan = Convert.ToDecimal(collection["GiaBan"]),
                    GiaNhap = Convert.ToDecimal(collection["GiaNhap"]),
                    SoLuongTon = Convert.ToInt32(collection["SoLuongTon"]),
                    MoTa = collection["MoTa"],
                    BaoHanh = string.IsNullOrEmpty(collection["BaoHanh"]) ? (int?)null : Convert.ToInt32(collection["BaoHanh"]),
                    NgayNhap = DateTime.Now,
                    TrangThai = collection["TrangThai"] == "true",
                    MaKM = string.IsNullOrEmpty(collection["MaKM"]) ? (int?)null : Convert.ToInt32(collection["MaKM"]),
                    // Thông số kỹ thuật
                    ManHinh = collection["ManHinh"],
                    HeDieuHanh = collection["HeDieuHanh"],
                    CPU = collection["CPU"],
                    RAM = collection["RAM"],
                    ROM = collection["ROM"],
                    CameraTruoc = collection["CameraTruoc"],
                    CameraSau = collection["CameraSau"],
                    Pin = collection["Pin"],
                    SIM = collection["SIM"]
                };

                db.SanPhams.InsertOnSubmit(sanPham);
                db.SubmitChanges();
                TempData["SuccessMessage"] = "Thêm sản phẩm thành công!";
                return RedirectToAction("Sanpham");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm sản phẩm: " + ex.Message;
                LoadDropdownLists();
                return View();
            }
        }

        // GET: Sửa sản phẩm
        public ActionResult SuaSanpham(int id)
        {
            var sanPham = db.SanPhams.FirstOrDefault(s => s.MaSP == id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            LoadDropdownLists(sanPham.MaDM, sanPham.MaNCC, sanPham.MaKM);
            return View(sanPham);
        }

        // POST: Sửa sản phẩm
        [HttpPost]
        public ActionResult SuaSanpham(int id, FormCollection collection)
        {
            try
            {
                var sanPham = db.SanPhams.FirstOrDefault(s => s.MaSP == id);
                if (sanPham != null)
                {
                    sanPham.TenSP = collection["TenSP"];
                    sanPham.MaDM = Convert.ToInt32(collection["MaDM"]);
                    sanPham.MaNCC = string.IsNullOrEmpty(collection["MaNCC"]) ? (int?)null : Convert.ToInt32(collection["MaNCC"]);
                    sanPham.GiaBan = Convert.ToDecimal(collection["GiaBan"]);
                    sanPham.GiaNhap = Convert.ToDecimal(collection["GiaNhap"]);
                    sanPham.SoLuongTon = Convert.ToInt32(collection["SoLuongTon"]);
                    sanPham.MoTa = collection["MoTa"];
                    sanPham.BaoHanh = string.IsNullOrEmpty(collection["BaoHanh"]) ? (int?)null : Convert.ToInt32(collection["BaoHanh"]);
                    sanPham.TrangThai = collection["TrangThai"] == "true";
                    sanPham.MaKM = string.IsNullOrEmpty(collection["MaKM"]) ? (int?)null : Convert.ToInt32(collection["MaKM"]);
                    // Thông số kỹ thuật
                    sanPham.ManHinh = collection["ManHinh"];
                    sanPham.HeDieuHanh = collection["HeDieuHanh"];
                    sanPham.CPU = collection["CPU"];
                    sanPham.RAM = collection["RAM"];
                    sanPham.ROM = collection["ROM"];
                    sanPham.CameraTruoc = collection["CameraTruoc"];
                    sanPham.CameraSau = collection["CameraSau"];
                    sanPham.Pin = collection["Pin"];
                    sanPham.SIM = collection["SIM"];

                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công!";
                }
                return RedirectToAction("Sanpham");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi cập nhật sản phẩm: " + ex.Message;
                LoadDropdownLists();
                return View();
            }
        }

        // GET: Xóa sản phẩm
        public ActionResult XoaSanpham(int id)
        {
            var sanPham = db.SanPhams.FirstOrDefault(s => s.MaSP == id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            return View(sanPham);
        }

        // POST: Xóa sản phẩm
        [HttpPost, ActionName("XoaSanpham")]
        public ActionResult XoaSanphamConfirmed(int id)
        {
            try
            {
                var sanPham = db.SanPhams.FirstOrDefault(s => s.MaSP == id);
                if (sanPham != null)
                {
                    // Kiểm tra ràng buộc trước khi xóa
                    bool hasOrderDetails = db.ChiTietDonHangs.Any(ct => ct.MaSP == id);
                    bool hasImages = db.HinhAnhSPs.Any(h => h.MaSP == id);

                    if (hasOrderDetails || hasImages)
                    {
                        TempData["ErrorMessage"] = "Không thể xóa sản phẩm vì có đơn hàng hoặc hình ảnh liên quan!";
                        return RedirectToAction("XoaSanpham", new { id = id });
                    }

                    db.SanPhams.DeleteOnSubmit(sanPham);
                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Xóa sản phẩm thành công!";
                }
                return RedirectToAction("Sanpham");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa sản phẩm: " + ex.Message;
                return RedirectToAction("XoaSanpham", new { id = id });
            }
        }

        // Hàm tải dropdownlist
        private void LoadDropdownLists(int? selectedMaDM = null, int? selectedMaNCC = null, int? selectedMaKM = null)
        {
            ViewBag.MaDM = new SelectList(db.DanhMucs, "MaDM", "TenDM", selectedMaDM);
            ViewBag.MaNCC = new SelectList(db.NhaCungCaps, "MaNCC", "TenNCC", selectedMaNCC);
            ViewBag.MaKM = new SelectList(db.KhuyenMais, "MaKM", "TenKM", selectedMaKM);
        }

        public ActionResult Hinhanhsp(int maSP)
        {
            var sanPham = db.SanPhams.FirstOrDefault(sp => sp.MaSP == maSP);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            var hinhAnhs = db.HinhAnhSPs.Where(h => h.MaSP == maSP).ToList();
            ViewBag.TenSP = sanPham.TenSP;
            ViewBag.MaSP = maSP;
            return View(hinhAnhs);
        }

        // GET: Thêm hình ảnh
        public ActionResult ThemHinhanhsp(int maSP)
        {
            ViewBag.MaSP = maSP;
            return View();
        }

        // POST: Thêm hình ảnh
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemHinhanhsp(int maSP, FormCollection collection, HttpPostedFileBase imageFile)
        {
            try
            {
                var urlHinh = (collection["URLHinh"] ?? string.Empty).Trim();

                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    var extension = Path.GetExtension(imageFile.FileName);
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension.ToLower()))
                    {
                        TempData["ErrorMessage"] = "Chỉ hỗ trợ file ảnh: .jpg, .jpeg, .png, .gif, .webp";
                        return RedirectToAction("ThemHinhanhsp", new { maSP = maSP });
                    }

                    var fileName = Guid.NewGuid().ToString("N") + extension.ToLower();
                    var folderPath = Server.MapPath("~/Assmito/img");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    var savePath = Path.Combine(folderPath, fileName);
                    imageFile.SaveAs(savePath);
                    urlHinh = fileName;
                }

                if (string.IsNullOrWhiteSpace(urlHinh))
                {
                    TempData["ErrorMessage"] = "Vui lòng chọn ảnh từ máy hoặc nhập tên file ảnh.";
                    return RedirectToAction("ThemHinhanhsp", new { maSP = maSP });
                }

            var hinhAnh = new HinhAnhSP
            {
                MaSP = maSP,
                URLHinh = urlHinh,
                LaAnhChinh = collection["LaAnhChinh"] == "true"
            };

                db.HinhAnhSPs.InsertOnSubmit(hinhAnh);
                db.SubmitChanges();
                TempData["SuccessMessage"] = "Thêm hình ảnh thành công!";
                return RedirectToAction("Hinhanhsp", new { maSP = maSP });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm hình ảnh: " + ex.Message;
                return RedirectToAction("ThemHinhanhsp", new { maSP = maSP });
            }
        }
       
        

        // POST: Đặt làm ảnh chính
        public ActionResult DatLamAnhChinh(int maHinh, int maSP)
        {
          
            
                // Hủy tất cả ảnh chính hiện có
  
                // Đặt ảnh mới làm ảnh chính
                var hinhAnh = db.HinhAnhSPs.FirstOrDefault(h => h.MaHinh == maHinh);
                if (hinhAnh != null)
                {
                    hinhAnh.LaAnhChinh = true;
                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Đặt làm ảnh chính thành công!";
                }
                return RedirectToAction("Hinhanhsp", new { maSP = maSP });
            
       
        }

        // POST: Xóa hình ảnh
        [HttpPost]
        public ActionResult XoaHinhanhsp(int maHinh, int maSP)
        {
            try
            {
                var hinhAnh = db.HinhAnhSPs.FirstOrDefault(h => h.MaHinh == maHinh);
                if (hinhAnh != null)
                {
                    db.HinhAnhSPs.DeleteOnSubmit(hinhAnh);
                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Xóa hình ảnh thành công!";
                }
                return RedirectToAction("Hinhanhsp", new { maSP = maSP });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa hình ảnh: " + ex.Message;
                return RedirectToAction("Hinhanhsp", new { maSP = maSP });
            }
        }
    }
}