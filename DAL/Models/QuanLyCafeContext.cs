using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DAL.Models
{
    public partial class QuanLyCafeContext : DbContext
    {
        public QuanLyCafeContext()
        {
        }

        public QuanLyCafeContext(DbContextOptions<QuanLyCafeContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Ban> Ban { get; set; }
        public virtual DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
        public virtual DbSet<DoUong> DoUong { get; set; }
        public virtual DbSet<HoaDon> HoaDon { get; set; }
        public virtual DbSet<KhachHang> KhachHang { get; set; }
        public virtual DbSet<LoaiDoUong> LoaiDoUong { get; set; }
        public virtual DbSet<TaiKhoan> TaiKhoan { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=QuanLyCafe;Integrated Security=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ban>(entity =>
            {
                entity.Property(e => e.KhuVuc).HasMaxLength(50);

                entity.Property(e => e.TenBan).HasMaxLength(50);

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(N'Trống')");
            });

            modelBuilder.Entity<ChiTietHoaDon>(entity =>
            {
                entity.Property(e => e.GhiChu).HasMaxLength(255);

                entity.HasOne(d => d.IdDoUongNavigation)
                    .WithMany(p => p.ChiTietHoaDon)
                    .HasForeignKey(d => d.IdDoUong)
                    .HasConstraintName("FK__ChiTietHo__IdDoU__4BAC3F29");

                entity.HasOne(d => d.IdHoaDonNavigation)
                    .WithMany(p => p.ChiTietHoaDon)
                    .HasForeignKey(d => d.IdHoaDon)
                    .HasConstraintName("FK__ChiTietHo__IdHoa__4AB81AF0");
            });

            modelBuilder.Entity<DoUong>(entity =>
            {
                entity.Property(e => e.HinhAnh).HasMaxLength(255);

                entity.Property(e => e.TenDoUong).HasMaxLength(100);

                entity.HasOne(d => d.IdLoaiNavigation)
                    .WithMany(p => p.DoUong)
                    .HasForeignKey(d => d.IdLoai)
                    .HasConstraintName("FK__DoUong__IdLoai__412EB0B6");
            });

            modelBuilder.Entity<HoaDon>(entity =>
            {
                entity.Property(e => e.NgayTao)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.NgayThanhToan).HasColumnType("datetime");

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(N'Chưa thanh toán')");

                entity.HasOne(d => d.IdBanNavigation)
                    .WithMany(p => p.HoaDon)
                    .HasForeignKey(d => d.IdBan)
                    .HasConstraintName("FK__HoaDon__IdBan__45F365D3");

                entity.HasOne(d => d.IdKhachHangNavigation)
                    .WithMany(p => p.HoaDon)
                    .HasForeignKey(d => d.IdKhachHang)
                    .HasConstraintName("FK__HoaDon__IdKhachH__47DBAE45");

                entity.HasOne(d => d.IdNhanVienNavigation)
                    .WithMany(p => p.HoaDon)
                    .HasForeignKey(d => d.IdNhanVien)
                    .HasConstraintName("FK__HoaDon__IdNhanVi__46E78A0C");
            });

            modelBuilder.Entity<KhachHang>(entity =>
            {
                entity.Property(e => e.HoTen).HasMaxLength(100);

                entity.Property(e => e.SoDienThoai).HasMaxLength(15);
            });

            modelBuilder.Entity<LoaiDoUong>(entity =>
            {
                entity.Property(e => e.TenLoai).HasMaxLength(100);
            });

            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.HasIndex(e => e.TenDangNhap)
                    .HasName("UQ__TaiKhoan__55F68FC0B09EE5E9")
                    .IsUnique();

                entity.Property(e => e.HoTen).HasMaxLength(100);

                entity.Property(e => e.MatKhau).HasMaxLength(50);

                entity.Property(e => e.TenDangNhap).HasMaxLength(50);

                entity.Property(e => e.VaiTro).HasMaxLength(20);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
