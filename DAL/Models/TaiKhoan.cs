using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DAL.Models
{
    public partial class TaiKhoan
    {
        public TaiKhoan()
        {
            HoaDon = new HashSet<HoaDon>();
        }

        public int Id { get; set; }
        public string HoTen { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; }

        public virtual ICollection<HoaDon> HoaDon { get; set; }
    }
}
