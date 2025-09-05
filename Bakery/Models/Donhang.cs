using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Bakery.Models;

public partial class Donhang
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int MaDonHang { get; set; }

    public DateOnly? NgayDat { get; set; }

    public string? NguoiNhan { get; set; }

    public string? DiaChiNhan { get; set; }

    public string? SoDienThoai { get; set; }

    public string? Email { get; set; }

    public decimal? PhiVanChuyen { get; set; }

    public string? PhuongThucVanChuyen { get; set; }

    public decimal? TongTien { get; set; }

    public string? TrangThai { get; set; }

    public int? MaPhuongThucThanhToan { get; set; }

    public string? MaTaiKhoan { get; set; }

    public virtual ICollection<Chitietdonhang> Chitietdonhangs { get; set; } = new List<Chitietdonhang>();

    public virtual Phuongthucthanhtoan? MaPhuongThucThanhToanNavigation { get; set; }

    public virtual Taikhoan? MaTaiKhoanNavigation { get; set; }

    public virtual ICollection<Magiamgium> Magiamgia { get; set; } = new List<Magiamgium>();
}
