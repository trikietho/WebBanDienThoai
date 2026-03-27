using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebBanDienThoai.Models
{
    public class DataSanPham
    {     
            public int MaSP { get; set; }
            public string TenSP { get; set; }
            public decimal GiaBan { get; set; }
            public string MoTa { get; set; }
            public string TenKM { get; set; }
            public int? PhanTramGiam { get; set; }
            public decimal? GiamTrucTiep { get; set; }
            public string TenNCC { get; set; } // Giả sử NhaCungCap có cột TenNCC
            public string TenDM { get; set; }  // Giả sử DanhMuc có cột TenDM
            public string ManHinh { get; set; }
            public string HeDieuHanh { get; set; }
            public string CPU { get; set; }
            public string RAM { get; set; }
            public string ROM { get; set; }
            public string CameraTruoc { get; set; }
            public string CameraSau { get; set; }
            public string Pin { get; set; }
            public string SIM { get; set; }
            public string AnhChinh { get; set; }
            public List<string> DanhSachHinh { get; set; }
        
    }
}