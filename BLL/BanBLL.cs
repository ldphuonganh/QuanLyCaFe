using System;
using System.Collections.Generic;
using System.Linq;
using DAL.Models; // Quan trọng: Phải trỏ đúng vào thư mục chứa Context và các class Ban

namespace BLL
{
    public class BanBLL
    {
        // Thay vì dùng BanDAL, ta dùng Context của Entity Framework
        private QuanLyCafeContext db = new QuanLyCafeContext();

        // 1. Lấy danh sách (Dùng LINQ)
        public List<Ban> LayDanhSachBan() => db.Ban.ToList();

        // 2. Thêm bàn
        public bool ThemBan(string ten, string khu)
        {
            try
            {
                db.Ban.Add(new Ban { TenBan = ten, KhuVuc = khu, TrangThai = "Trống" });
                return db.SaveChanges() > 0;
            }
            catch { return false; }
        }

        // 3. Sửa bàn
        public bool SuaBan(int id, string ten, string khu)
        {
            try
            {
                var b = db.Ban.Find(id);
                if (b == null) return false;
                b.TenBan = ten;
                b.KhuVuc = khu;
                return db.SaveChanges() > 0;
            }
            catch { return false; }
        }

        // 4. Xóa bàn
        public bool XoaBan(int id)
        {
            try
            {
                var b = db.Ban.Find(id);
                if (b == null) return false;
                db.Ban.Remove(b);
                return db.SaveChanges() > 0;
            }
            catch { return false; }
        }
        public bool SuaBan(int id, string ten, string khu, string trangThai = "Trống")
        {
            try
            {
                // Giả sử bạn dùng Entity Framework (db là DbContext)
                var ban = db.Ban.Find(id);
                if (ban != null)
                {
                    ban.TenBan = ten;
                    ban.KhuVuc = khu;
                    ban.TrangThai = trangThai; // Cập nhật trạng thái để nút "Ẩn" hoạt động
                    db.SaveChanges();
                    return true; // Trả về true nếu thành công
                }
                return false; // Trả về false nếu không tìm thấy ID
            }
            catch
            {
                return false; // Trả về false nếu xảy ra lỗi ngoại lệ
            }
        }
    }
}