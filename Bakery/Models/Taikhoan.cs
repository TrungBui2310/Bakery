using System;
using System.Collections.Generic;

namespace Bakery.Models;

public partial class Taikhoan
{
    public string MaTaiKhoan { get; set; }

    public string? HoTen { get; set; }

    public string? DiaChi { get; set; }

    public string? SoDienThoai { get; set; }

    public string? Email { get; set; }

    public string? MatKhau { get; set; }

    public int? MaGioHang { get; set; }
    public int? Role { get; set; }    
    public bool HieuLuc { get; set; }    
    public string? RandomKey { get; set; }

    public virtual ICollection<Donhang> Donhangs { get; set; } = new List<Donhang>();

    public virtual Giohang? MaGioHangNavigation { get; set; }
}
