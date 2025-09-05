using System;
using System.Collections.Generic;

namespace Bakery.Models;

public partial class Giohang
{
    public int MaGioHang { get; set; }

    public decimal? TongTien { get; set; }

    public virtual ICollection<Chitietgiohang> Chitietgiohangs { get; set; } = new List<Chitietgiohang>();

    public virtual ICollection<Taikhoan> Taikhoans { get; set; } = new List<Taikhoan>();
}
