using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DAL.Models
{
    public partial class ChiTietHoaDon
    {
        public int Id { get; set; }
        public int? IdHoaDon { get; set; }
        public int? IdDoUong { get; set; }
        public int? SoLuong { get; set; }
        public string GhiChu { get; set; }

        public virtual DoUong IdDoUongNavigation { get; set; }
        public virtual HoaDon IdHoaDonNavigation { get; set; }
    }
}
