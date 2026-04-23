using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DAL.Models
{
    public partial class LoaiDoUong
    {
        public LoaiDoUong()
        {
            DoUong = new HashSet<DoUong>();
        }

        public int Id { get; set; }
        public string TenLoai { get; set; }

        public virtual ICollection<DoUong> DoUong { get; set; }
    }
}
