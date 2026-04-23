using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DAL.Models
{
    public partial class HoaDon
    {
        public HoaDon()
        {
            ChiTietHoaDon = new HashSet<ChiTietHoaDon>();
        }

        public int Id { get; set; }
        public int? IdBan { get; set; }
        public int? IdNhanVien { get; set; }
        public int? IdKhachHang { get; set; }
        public DateTime? NgayTao { get; set; }
        public string TrangThai { get; set; }
        public double? TongTien { get; set; }
        public DateTime? NgayThanhToan { get; set; }

        public virtual Ban IdBanNavigation { get; set; }
        public virtual KhachHang IdKhachHangNavigation { get; set; }
        public virtual TaiKhoan IdNhanVienNavigation { get; set; }
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDon { get; set; }
    }
}
