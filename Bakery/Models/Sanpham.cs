using System;
using System.Collections.Generic;

namespace Bakery.Models;

public partial class Sanpham
{
    public int MaSanPham { get; set; }

    public string? TenSanPham { get; set; }

    public string? TheLoai { get; set; }

    public decimal? GiaBan { get; set; }

    public string? KichThuoc { get; set; }

    public string? AnhMinhHoa { get; set; }

    public string? HuongVi { get; set; }

    public int? MaTheLoai { get; set; }

    public string? MoTa { get; set; }
    public int? SLTonKho { get; set; }
    public DateOnly? NgaySanXuat { get; set; }
    public DateOnly? NgayHetHan { get; set; }
    public int? SoNgayConLai
    {
        get
        {
            if (NgayHetHan.HasValue)
            {
                var hetHan = NgayHetHan.Value.ToDateTime(TimeOnly.MinValue);
                return (hetHan - DateTime.Today).Days;
            }
            return null;
        }
    }

    public virtual ICollection<Chitietdonhang> Chitietdonhangs { get; set; } = new List<Chitietdonhang>();

    public virtual ICollection<Chitietgiohang> Chitietgiohangs { get; set; } = new List<Chitietgiohang>();

    public virtual Theloai? MaTheLoaiNavigation { get; set; }
}
