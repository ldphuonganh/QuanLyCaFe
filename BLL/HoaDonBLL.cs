using System;
using System.Collections.Generic;
using System.Linq;
using DAL.Models;
using System.Data.Entity;

namespace BLL
{
    public class HoaDonBLL
    {
        private QuanLyCafeContext db = new QuanLyCafeContext();

        public int LayHoaDonTheoBan(int idBan)
        {
            var hd = db.HoaDon.FirstOrDefault(p => p.IdBan == idBan && p.TrangThai == "Chưa thanh toán");
            return hd != null ? hd.Id : -1;
        }

        public void TaoHoaDon(int idBan, int? idKhachHang)
        {
            try
            {
                HoaDon moi = new HoaDon
                {
                    IdBan = idBan,
                    IdKhachHang = idKhachHang,
                    NgayTao = DateTime.Now,
                    TrangThai = "Chưa thanh toán"
                };
                db.HoaDon.Add(moi);

                var ban = db.Ban.Find(idBan);
                if (ban != null) ban.TrangThai = "Có người";

                db.SaveChanges();
                System.Diagnostics.Debug.WriteLine($"Tạo hóa đơn thành công: IdBan={idBan}, IdKhachHang={idKhachHang}");
            }
            catch (Exception ex) { throw ex; }
        }

        public void ThanhToan(int idHoaDon, double tongTien, int idBan, int idNhanVien, int? idKhachHang)
        {
            try
            {
                var hd = db.HoaDon.Find(idHoaDon);
                if (hd != null)
                {
                    hd.TrangThai = "Đã thanh toán";
                    hd.NgayThanhToan = DateTime.Now;
                    hd.TongTien = tongTien;
                    hd.IdNhanVien = idNhanVien;
                    hd.IdKhachHang = idKhachHang;

                    System.Diagnostics.Debug.WriteLine($"=== THANH TOÁN ===");
                    System.Diagnostics.Debug.WriteLine($"Hóa đơn: {idHoaDon}");
                    System.Diagnostics.Debug.WriteLine($"Nhân viên: {idNhanVien}");
                    System.Diagnostics.Debug.WriteLine($"Khách hàng: {idKhachHang}");
                    System.Diagnostics.Debug.WriteLine($"Tổng tiền: {tongTien}");
                }

                var ban = db.Ban.Find(idBan);
                if (ban != null) ban.TrangThai = "Trống";

                db.SaveChanges();
                System.Diagnostics.Debug.WriteLine("Lưu thành công!");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LỖI: {ex.Message}");
                throw ex;
            }
        }

        public bool XoaHoaDon(int idHoaDon, int idBan)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var hd = db.HoaDon.Find(idHoaDon);
                    if (hd != null)
                    {
                        var chiTiets = db.ChiTietHoaDon.Where(ct => ct.IdHoaDon == idHoaDon).ToList();
                        if (chiTiets.Any()) db.ChiTietHoaDon.RemoveRange(chiTiets);
                        db.HoaDon.Remove(hd);
                        var ban = db.Ban.Find(idBan);
                        if (ban != null) ban.TrangThai = "Trống";
                        db.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    return false;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        public void CapNhatKhachHangChoHoaDon(int idHoaDon, int? idKhachHang)
        {
            var hd = db.HoaDon.Find(idHoaDon);
            if (hd != null)
            {
                hd.IdKhachHang = idKhachHang;
                db.SaveChanges();
                System.Diagnostics.Debug.WriteLine($"Cập nhật khách hàng: Hóa đơn {idHoaDon} -> Khách {idKhachHang}");
            }
        }
    }
}