using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using DAL.Models;

namespace BLL
{
    public class TaiKhoanBLL
    {
        private QuanLyCafeContext db = new QuanLyCafeContext();

        private string EncryptPassword(string pass)
        {
            if (string.IsNullOrEmpty(pass)) return "";
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(pass); // Sửa ASCII thành UTF8
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }

        // Đăng nhập với validation
        public string DangNhap(string user, string pass, out string message)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(user))
            {
                message = "Tên đăng nhập không được để trống!";
                return null;
            }

            if (string.IsNullOrWhiteSpace(pass))
            {
                message = "Mật khẩu không được để trống!";
                return null;
            }

            if (user.Length < 3)
            {
                message = "Tên đăng nhập phải có ít nhất 3 ký tự!";
                return null;
            }

            string encryptedPass = EncryptPassword(pass);
            string u = user.Trim();

            var tk = db.TaiKhoan.FirstOrDefault(p => p.TenDangNhap == u && p.MatKhau == encryptedPass);

            if (tk == null)
            {
                message = "Sai tài khoản hoặc mật khẩu!";
                return null;
            }

            message = "Đăng nhập thành công!";
            return tk.VaiTro;
        }

        // Lấy danh sách tài khoản
        public object LayDanhSach()
        {
            return db.TaiKhoan.Select(p => new {
                p.Id,
                p.TenDangNhap,
                p.HoTen,
                p.VaiTro
            }).ToList();
        }

        // Thêm tài khoản mới (có validation)
        public bool Them(string user, string hoTen, string role, string pass)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(user))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(pass))
                {
                    return false;
                }

                if (pass.Length < 6)
                {
                    return false;
                }

                if (user.Length < 3)
                {
                    return false;
                }

                string u = user.Trim();

                if (db.TaiKhoan.Any(p => p.TenDangNhap == u)) return false;

                TaiKhoan moi = new TaiKhoan
                {
                    TenDangNhap = u,
                    HoTen = hoTen,
                    VaiTro = role,
                    MatKhau = EncryptPassword(pass)
                };

                db.TaiKhoan.Add(moi);
                return db.SaveChanges() > 0;
            }
            catch { return false; }
        }

        // Cập nhật thông tin tài khoản
        public bool Sua(string user, string hoTen, string role)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user)) return false;

                string u = user.Trim();
                var tk = db.TaiKhoan.FirstOrDefault(p => p.TenDangNhap == u);
                if (tk != null)
                {
                    tk.HoTen = hoTen;
                    tk.VaiTro = role;
                    return db.SaveChanges() > 0;
                }
                return false;
            }
            catch { return false; }
        }

        // Xóa tài khoản
        public bool Xoa(string user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user)) return false;

                string u = user.Trim();
                var tk = db.TaiKhoan.FirstOrDefault(p => p.TenDangNhap == u);
                if (tk != null)
                {
                    db.TaiKhoan.Remove(tk);
                    return db.SaveChanges() > 0;
                }
                return false;
            }
            catch { return false; }
        }

        // Đặt lại mật khẩu (có validation)
        public bool DatLaiMatKhau(string user, string newPass)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user)) return false;

                if (string.IsNullOrWhiteSpace(newPass))
                {
                    return false;
                }

                if (newPass.Length < 6)
                {
                    return false;
                }

                string u = user.Trim();
                var tk = db.TaiKhoan.FirstOrDefault(p => p.TenDangNhap == u);
                if (tk != null)
                {
                    tk.MatKhau = EncryptPassword(newPass);
                    return db.SaveChanges() > 0;
                }
                return false;
            }
            catch { return false; }
        }

        // Đổi mật khẩu (có kiểm tra mật khẩu cũ)
        public bool DoiMatKhau(string user, string oldPass, string newPass, out string message)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(user))
                {
                    message = "Tên đăng nhập không hợp lệ!";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(oldPass))
                {
                    message = "Vui lòng nhập mật khẩu cũ!";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(newPass))
                {
                    message = "Vui lòng nhập mật khẩu mới!";
                    return false;
                }

                if (newPass.Length < 6)
                {
                    message = "Mật khẩu mới phải có ít nhất 6 ký tự!";
                    return false;
                }

                string u = user.Trim();
                string encryptedOldPass = EncryptPassword(oldPass);

                var tk = db.TaiKhoan.FirstOrDefault(p => p.TenDangNhap == u && p.MatKhau == encryptedOldPass);

                if (tk == null)
                {
                    message = "Mật khẩu cũ không chính xác!";
                    return false;
                }

                tk.MatKhau = EncryptPassword(newPass);
                db.SaveChanges();

                message = "Đổi mật khẩu thành công!";
                return true;
            }
            catch (Exception)
            {
                message = "Lỗi hệ thống, vui lòng thử lại!";
                return false;
            }
        }
    }
}