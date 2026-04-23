using System;
using System.Collections.Generic;
using System.Linq;
using DAL.Models; // Namespace chứa QuanLyCafeContext và các Model

namespace BLL
{
    public class LoaiDoUongBLL
    {
        // Khởi tạo Context để làm việc trực tiếp với DB
        private QuanLyCafeContext db = new QuanLyCafeContext();

        // 1. Lấy danh sách loại đồ uống
        public List<LoaiDoUong> LayDanhSachLoai()
        {
            return db.LoaiDoUong.ToList();
        }

        // 2. Thêm loại đồ uống
        public bool ThemLoai(string ten)
        {
            try
            {
                LoaiDoUong moi = new LoaiDoUong
                {
                    TenLoai = ten // Lưu ý: Nếu Model máy sinh là Tenloai thì sửa chữ 'l' viết thường
                };
                db.LoaiDoUong.Add(moi);
                return db.SaveChanges() > 0;
            }
            catch { return false; }
        }

        // 3. Sửa loại đồ uống
        public bool SuaLoai(int id, string ten)
        {
            try
            {
                var loai = db.LoaiDoUong.Find(id);
                if (loai != null)
                {
                    loai.TenLoai = ten;
                    return db.SaveChanges() > 0;
                }
                return false;
            }
            catch { return false; }
        }

        // 4. Xóa loại đồ uống
        public bool XoaLoai(int id)
        {
            try
            {
                var loai = db.LoaiDoUong.Find(id);
                if (loai != null)
                {
                    db.LoaiDoUong.Remove(loai);
                    return db.SaveChanges() > 0;
                }
                return false;
            }
            catch
            {
                // Thường lỗi do có đồ uống thuộc loại này (ràng buộc khóa ngoại)
                return false;
            }
        }
    }
}