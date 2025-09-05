using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Bakery.Models;

public partial class QlbbContext : DbContext
{
    public QlbbContext()
    {
    }

    public QlbbContext(DbContextOptions<QlbbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Chitietdonhang> Chitietdonhangs { get; set; }

    public virtual DbSet<Chitietgiohang> Chitietgiohangs { get; set; }

    public virtual DbSet<Donhang> Donhangs { get; set; }

    public virtual DbSet<Giohang> Giohangs { get; set; }

    public virtual DbSet<Magiamgium> Magiamgia { get; set; }

    public virtual DbSet<Phuongthucthanhtoan> Phuongthucthanhtoans { get; set; }

    public virtual DbSet<Sanpham> Sanphams { get; set; }

    public virtual DbSet<Taikhoan> Taikhoans { get; set; }

    public virtual DbSet<Theloai> Theloais { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=ADMIN\\MSSQLSERVER01;Initial Catalog=QLBB;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chitietdonhang>(entity =>
        {
            entity.HasKey(e => new { e.MaSanPham, e.MaDonHang }).HasName("PK__CHITIETD__3BEE1C67103F5ADD");

            entity.ToTable("CHITIETDONHANG");

            entity.Property(e => e.ThanhTien).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.Chitietdonhangs)
                .HasForeignKey(d => d.MaDonHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CHITIETDO__MaDon__33D4B598");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.Chitietdonhangs)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CHITIETDO__MaSan__34C8D9D1");
        });

        modelBuilder.Entity<Chitietgiohang>(entity =>
        {
            entity.HasKey(e => new { e.MaSanPham, e.MaGioHang }).HasName("PK__CHITIETG__D59745F7BBF468FF");

            entity.ToTable("CHITIETGIOHANG");

            entity.Property(e => e.ThanhTien).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaGioHangNavigation).WithMany(p => p.Chitietgiohangs)
                .HasForeignKey(d => d.MaGioHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CHITIETGI__MaGio__35BCFE0A");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.Chitietgiohangs)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CHITIETGI__MaSan__36B12243");
        });

        modelBuilder.Entity<Donhang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang).HasName("PK__DONHANG__129584ADD521DA31");

            entity.ToTable("DONHANG");

            entity.Property(e => e.MaDonHang).ValueGeneratedOnAdd();

            entity.Property(e => e.DiaChiNhan).HasMaxLength(500);
            entity.Property(e => e.Email)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.NguoiNhan).HasMaxLength(500);
            entity.Property(e => e.PhiVanChuyen).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.PhuongThucVanChuyen).HasMaxLength(500);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaPhuongThucThanhToanNavigation).WithMany(p => p.Donhangs)
                .HasForeignKey(d => d.MaPhuongThucThanhToan)
                .HasConstraintName("FK__DONHANG__MaPhuon__37A5467C");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.Donhangs)
                .HasForeignKey(d => d.MaTaiKhoan)
                .HasConstraintName("FK__DONHANG__MaTaiKh__38996AB5");
        });

        modelBuilder.Entity<Giohang>(entity =>
        {
            entity.HasKey(e => e.MaGioHang).HasName("PK__GIOHANG__F5001DA3BF711CBC");

            entity.ToTable("GIOHANG");

            entity.Property(e => e.MaGioHang).ValueGeneratedNever();
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");
        });

        modelBuilder.Entity<Magiamgium>(entity =>
        {
            entity.HasKey(e => e.MaGiamGia).HasName("PK__MAGIAMGI__EF9458E456A69402");

            entity.ToTable("MAGIAMGIA");

            entity.Property(e => e.MaGiamGia).ValueGeneratedNever();
            entity.Property(e => e.DieuKienApDung).HasMaxLength(500);

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.Magiamgia)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK__MAGIAMGIA__MaDon__398D8EEE");
        });

        modelBuilder.Entity<Phuongthucthanhtoan>(entity =>
        {
            entity.HasKey(e => e.MaPhuongThucThanhToan).HasName("PK__PHUONGTH__D02708991D6F103A");

            entity.ToTable("PHUONGTHUCTHANHTOAN");

            entity.Property(e => e.MaPhuongThucThanhToan).ValueGeneratedNever();
            entity.Property(e => e.MoTa).HasColumnType("text");
            entity.Property(e => e.TenPhuongThucThanhToan).HasMaxLength(500);
        });

        modelBuilder.Entity<Sanpham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham).HasName("PK__SANPHAM__FAC7442DA44E19BE");

            entity.ToTable("SANPHAM");

            entity.Property(e => e.MaSanPham).ValueGeneratedNever();
            entity.Property(e => e.AnhMinhHoa).HasMaxLength(1000);
            entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.HuongVi).HasMaxLength(250);
            entity.Property(e => e.KichThuoc).HasMaxLength(250);
            entity.Property(e => e.MoTa).HasMaxLength(250);
            entity.Property(e => e.TenSanPham).HasMaxLength(500);
            entity.Property(e => e.TheLoai).HasMaxLength(500);

            entity.HasOne(d => d.MaTheLoaiNavigation).WithMany(p => p.Sanphams)
                .HasForeignKey(d => d.MaTheLoai)
                .HasConstraintName("FK__SANPHAM__MaTheLo__3A81B327");
        });

        modelBuilder.Entity<Taikhoan>(entity =>
        {
            entity.HasKey(e => e.MaTaiKhoan).HasName("PK__TAIKHOAN__AD7C6529069AC8BA");

            entity.ToTable("TAIKHOAN");

            entity.Property(e => e.MaTaiKhoan).ValueGeneratedNever();
            entity.Property(e => e.DiaChi).HasMaxLength(500);
            entity.Property(e => e.Email)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.HoTen).HasMaxLength(500);
            entity.Property(e => e.MatKhau)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(11)
                .IsUnicode(false);

            entity.HasOne(d => d.MaGioHangNavigation).WithMany(p => p.Taikhoans)
                .HasForeignKey(d => d.MaGioHang)
                .HasConstraintName("FK__TAIKHOAN__MaGioH__3B75D760");


            entity.Property(e => e.Role)
        .HasMaxLength(50)             // NVARCHAR(50)
        .IsUnicode(true);             // nvarchar = unicode

            entity.Property(e => e.HieuLuc)
                .HasColumnType("bit");        // kiểu bit

            entity.Property(e => e.RandomKey)
                .HasMaxLength(50)             // VARCHAR(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Theloai>(entity =>
        {
            entity.HasKey(e => e.MaTheLoai).HasName("PK__THELOAI__D73FF34ABEC4F329");

            entity.ToTable("THELOAI");

            entity.Property(e => e.MaTheLoai).ValueGeneratedNever();
            entity.Property(e => e.TenTheLoai).HasMaxLength(500);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
