using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DAL.Models
{
    public partial class KhachHang
    {
        public KhachHang()
        {
            HoaDon = new HashSet<HoaDon>();
        }

        public int Id { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }

        public virtual ICollection<HoaDon> HoaDon { get; set; }
    }
}
