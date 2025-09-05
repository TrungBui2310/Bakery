using System;
using System.Collections.Generic;

namespace Bakery.Models;

public partial class Chitietgiohang
{
    public int MaSanPham { get; set; }

    public int MaGioHang { get; set; }

    public int? SoLuong { get; set; }

    public decimal? ThanhTien { get; set; }

    public virtual Giohang MaGioHangNavigation { get; set; } = null!;

    public virtual Sanpham MaSanPhamNavigation { get; set; } = null!;
}
