using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DAL.Models; // Namespace chứa QuanLyCafeContext và Entity KhachHang

namespace BLL
{
    public class KhachHangBLL
    {
        // Khởi tạo đối tượng Context để thao tác với Cơ sở dữ liệu thông qua EF Core
        private QuanLyCafeContext db = new QuanLyCafeContext();

        // --- HÀM LẤY DANH SÁCH ---
        public List<KhachHang> LayDanhSach()
        {
            return db.KhachHang.ToList();
        }

        // --- HÀM THÊM KHÁCH HÀNG ---
        public bool Them(string hoTen, string sdt, out string message)
        {
            // 1. Kiểm tra tính hợp lệ của dữ liệu đầu vào
            if (!KiemTraHopLe(hoTen, sdt, out message)) return false;

            try
            {
                string sdtTrim = sdt.Trim();
                // 2. Kiểm tra số điện thoại tồn tại (Sử dụng tên SoDienThoai theo Model của bạn)
                bool daTonTai = db.KhachHang.Any(k => k.SoDienThoai == sdtTrim);
                if (daTonTai)
                {
                    message = "Số điện thoại này đã được đăng ký cho một khách hàng khác!";
                    return false;
                }

                // 3. Tạo đối tượng mới để lưu
                KhachHang moi = new KhachHang
                {
                    HoTen = hoTen.Trim(), // Sử dụng HoTen theo Model
                    SoDienThoai = sdtTrim // Sử dụng SoDienThoai theo Model
                };

                db.KhachHang.Add(moi);
                db.SaveChanges();

                message = "Thêm mới khách hàng thành công!";
                return true;
            }
            catch (Exception)
            {
                message = "Lỗi: Không thể lưu khách hàng vào Cơ sở dữ liệu!";
                return false;
            }
        }

        // --- HÀM SỬA THÔNG TIN KHÁCH HÀNG ---
        public bool Sua(int id, string hoTen, string sdt, out string message)
        {
            if (id <= 0)
            {
                message = "Vui lòng chọn một khách hàng cụ thể để sửa!";
                return false;
            }

            if (!KiemTraHopLe(hoTen, sdt, out message)) return false;

            try
            {
                // Tìm khách hàng theo ID khóa chính
                var kh = db.KhachHang.Find(id);
                if (kh != null)
                {
                    kh.HoTen = hoTen.Trim();
                    kh.SoDienThoai = sdt.Trim();

                    db.SaveChanges();
                    message = "Cập nhật thông tin khách hàng thành công!";
                    return true;
                }

                message = "Không tìm thấy khách hàng trong hệ thống!";
                return false;
            }
            catch (Exception)
            {
                message = "Lỗi: Cập nhật thông tin thất bại!";
                return false;
            }
        }

        // --- HÀM XÓA KHÁCH HÀNG ---
        public bool Xoa(int id, out string message)
        {
            if (id <= 0)
            {
                message = "Vui lòng chọn khách hàng cần xóa!";
                return false;
            }

            try
            {
                var kh = db.KhachHang.Find(id);
                if (kh != null)
                {
                    db.KhachHang.Remove(kh);
                    db.SaveChanges();
                    message = "Đã xóa khách hàng thành công!";
                    return true;
                }
                message = "Lỗi: Không tìm thấy khách hàng!";
                return false;
            }
            catch (Exception)
            {
                // EF sẽ quăng lỗi nếu khách hàng đã có dữ liệu liên quan ở bảng HoaDon
                message = "Lỗi: Khách hàng này đã có lịch sử hóa đơn, không thể xóa để đảm bảo dữ liệu!";
                return false;
            }
        }

        // --- HÀM KIỂM TRA DỮ LIỆU (VALIDATION) ---
        private bool KiemTraHopLe(string hoTen, string sdt, out string msg)
        {
            msg = "";
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                msg = "Tên khách hàng không được để trống!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(sdt))
            {
                msg = "Số điện thoại không được để trống!";
                return false;
            }
            if (hoTen.Trim().Length < 2)
            {
                msg = "Tên khách hàng quá ngắn (tối thiểu 2 ký tự)!";
                return false;
            }
            // Kiểm tra định dạng số điện thoại Việt Nam
            if (!Regex.IsMatch(sdt.Trim(), @"^0\d{9,10}$"))
            {
                msg = "Số điện thoại không hợp lệ! (Phải bắt đầu bằng số 0 và có 10-11 chữ số)";
                return false;
            }
            return true;
        }
    }
}