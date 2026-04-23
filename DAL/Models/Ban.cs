using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DAL.Models
{
    public partial class Ban
    {
        public Ban()
        {
            HoaDon = new HashSet<HoaDon>();
        }

        public int Id { get; set; }
        public string TenBan { get; set; }
        public string KhuVuc { get; set; }
        public string TrangThai { get; set; }

        public virtual ICollection<HoaDon> HoaDon { get; set; }
    }
}
