using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bakery.Models;

public partial class Chitietdonhang
{
    public int MaSanPham { get; set; }

    public int MaDonHang { get; set; }

    public int? SoLuong { get; set; }

    public decimal? ThanhTien { get; set; }

    [ForeignKey("MaDonHang")]
    public virtual Donhang MaDonHangNavigation { get; set; } = null!;
    [ForeignKey("MaSanPham")]
    public virtual Sanpham MaSanPhamNavigation { get; set; } = null!;
}
