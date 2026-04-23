using System;
using System.Collections.Generic;
using System.Linq;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BLL
{
    public class ChiTietHoaDonBLL
    {
        private QuanLyCafeContext db = new QuanLyCafeContext();

        public List<ChiTietHoaDon> LayChiTiet(int idHD)
        {
            // Đã thêm Include để lấy thông tin Đồ Uống (Tên, Giá)
            return db.ChiTietHoaDon
                     .Include(p => p.IdDoUongNavigation)
                     .Where(p => p.IdHoaDon == idHD)
                     .ToList();
        }

        public void ThemMon(int idHD, int idDoUong, int soLuong, string ghiChu)
        {
            // Tìm chi tiết hóa đơn khớp CẢ ID đồ uống VÀ nội dung Ghi chú
            var chiTiet = db.ChiTietHoaDon.FirstOrDefault(p =>
                p.IdHoaDon == idHD &&
                p.IdDoUong == idDoUong &&
                p.GhiChu == ghiChu); // <-- Thêm điều kiện này

            if (chiTiet != null)
            {
                // Nếu trùng hoàn toàn (cùng món, cùng ghi chú) thì mới cộng dồn
                chiTiet.SoLuong += soLuong;
            }
            else
            {
                // Nếu món mới HOẶC cùng món nhưng ghi chú khác nhau -> Thêm dòng mới
                ChiTietHoaDon newCT = new ChiTietHoaDon
                {
                    IdHoaDon = idHD,
                    IdDoUong = idDoUong,
                    SoLuong = soLuong,
                    GhiChu = ghiChu
                };
                db.ChiTietHoaDon.Add(newCT);
            }
            db.SaveChanges();
        }

        public void XoaMon(int idCT)
        {
            var ct = db.ChiTietHoaDon.Find(idCT);
            if (ct != null) { db.ChiTietHoaDon.Remove(ct); db.SaveChanges(); }
        }
    }
}