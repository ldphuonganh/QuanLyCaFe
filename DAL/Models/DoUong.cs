using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DAL.Models
{
    public partial class DoUong
    {
        public DoUong()
        {
            ChiTietHoaDon = new HashSet<ChiTietHoaDon>();
        }

        public int Id { get; set; }
        public string TenDoUong { get; set; }
        public double? GiaBan { get; set; }
        public int? IdLoai { get; set; }
        public string HinhAnh { get; set; }

        public virtual LoaiDoUong IdLoaiNavigation { get; set; }
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDon { get; set; }
    }
}
