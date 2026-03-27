using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebBanDienThoai.Models; // Assuming you have a Models namespace for your application
namespace WebBanDienThoai.Models
{
    public class ChiTietDonHangViewModel
    {
        public int tMaDH { get; set; }
        public int tMaSP { get; set; }
        public string tTenSP { get; set; }
        public int tSoLuong { get; set; }
        public decimal tDonGia { get; set; }
        public decimal tThanhTien { get; set; }
        public string tHinhAnh { get; set; }

        public bool DaDanhGia { get; set; }
        public int? SaoDanhGia { get; set; }
        public string NoiDungDanhGia { get; set; }
        public string NguoiDanhGia { get; set; }
    }
}