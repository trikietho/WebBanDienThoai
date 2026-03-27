using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebBanDienThoai.Models;
namespace WebBanDienThoai.Models
{
    public class ThongKeKhachHangViewModel
    {
        public int MaKH { get; set; }
        public string TenKH { get; set; }
        public int SoDonHang { get; set; }
        public decimal TongChiTieu { get; set; }
    }
}