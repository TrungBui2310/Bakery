using System;
using System.Collections.Generic;

namespace Bakery.Models;

public partial class Phuongthucthanhtoan
{
    public int MaPhuongThucThanhToan { get; set; }

    public string? TenPhuongThucThanhToan { get; set; }

    public string? MoTa { get; set; }

    public virtual ICollection<Donhang> Donhangs { get; set; } = new List<Donhang>();
}
