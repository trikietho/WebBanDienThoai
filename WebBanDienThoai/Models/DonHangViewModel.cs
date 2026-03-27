using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebBanDienThoai.Models; // Assuming you have a Models namespace for your application
namespace WebBanDienThoai.Models
{
    
    
    public class DonHangViewModel
    {
        public DonHang DonHang { get; set; }
        public List<ChiTietDonHangViewModel> ChiTiet { get; set; }
    }
}