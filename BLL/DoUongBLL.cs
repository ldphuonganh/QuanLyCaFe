using System;
using System.Collections.Generic;
using System.Linq;
using DAL.Models;
// QUAN TRỌNG: Dòng này bắt buộc phải có để sử dụng nạp dữ liệu liên quan
using System.Data.Entity;

namespace BLL
{
    public class DoUongBLL
    {
        private QuanLyCafeContext db = new QuanLyCafeContext();

        public List<DoUong> LayDanhSachDoUong()
        {
            try
            {
                // Sử dụng nạp dữ liệu nhanh (Eager Loading) thông qua string để tránh lỗi biên dịch
                // Nó sẽ lấy thông tin từ bảng LoaiDoUong thông qua khóa ngoại
                return db.DoUong.Include("IdLoaiNavigation").ToList();
            }
            catch
            {
                // Trường hợp hệ thống chưa cấu hình kịp navigation, trả về danh sách cơ bản
                return db.DoUong.ToList();
            }
        }

        public bool ThemDoUong(string ten, double gia, int idLoai, string anh)
        {
            try
            {
                DoUong moi = new DoUong
                {
                    TenDoUong = ten,
                    GiaBan = (double?)gia,
                    IdLoai = idLoai,
                    HinhAnh = anh
                };
                db.DoUong.Add(moi);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public bool SuaDoUong(int id, string ten, double gia, int idLoai, string anh)
        {
            try
            {
                var du = db.DoUong.Find(id);
                if (du != null)
                {
                    du.TenDoUong = ten;
                    du.GiaBan = (double?)gia;
                    du.IdLoai = idLoai;
                    du.HinhAnh = anh;
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch { return false; }
        }

        public bool XoaDoUong(int id)
        {
            try
            {
                var du = db.DoUong.Find(id);
                if (du != null)
                {
                    db.DoUong.Remove(du);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch { return false; }
        }
    }
}