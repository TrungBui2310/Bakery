using System;
using System.Collections.Generic;

namespace Bakery.Models;

public partial class Magiamgium
{
    public int MaGiamGia { get; set; }

    public double? PhanTramGiam { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    public string? DieuKienApDung { get; set; }

    public int? MaDonHang { get; set; }

    public virtual Donhang? MaDonHangNavigation { get; set; }
}
