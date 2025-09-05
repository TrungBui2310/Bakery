using System;
using System.Collections.Generic;

namespace Bakery.Models;

public partial class Theloai
{
    public int MaTheLoai { get; set; }

    public string? TenTheLoai { get; set; }

    public virtual ICollection<Sanpham> Sanphams { get; set; } = new List<Sanpham>();
}
