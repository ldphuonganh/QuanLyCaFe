using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DAL;
using System.Linq;
using DAL.Models;

namespace GUI
{
    public class frmLogin : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;
        private CheckBox chkShow;

        public frmLogin()
        {
            InitializeComponentCustom();
        }

        private void InitializeComponentCustom()
        {
            this.Text = "Đăng nhập hệ thống";
            this.Size = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label title = new Label()
            {
                Text = "☕ COFFEE LOGIN",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                AutoSize = false,
                Width = 400,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                Top = 20
            };

            Label lblUser = new Label() { Text = "Tài khoản:", Location = new Point(50, 80), Font = new Font("Segoe UI", 10), AutoSize = true };
            txtUsername = new TextBox() { Location = new Point(150, 80), Width = 180, Font = new Font("Segoe UI", 10) };

            Label lblPass = new Label() { Text = "Mật khẩu:", Location = new Point(50, 120), Font = new Font("Segoe UI", 10), AutoSize = true };
            txtPassword = new TextBox() { Location = new Point(150, 120), Width = 180, Font = new Font("Segoe UI", 10), UseSystemPasswordChar = true };

            chkShow = new CheckBox() { Text = "Hiện mật khẩu", Location = new Point(150, 150), Font = new Font("Segoe UI", 9), AutoSize = true, Cursor = Cursors.Hand };
            chkShow.CheckedChanged += (s, e) => { txtPassword.UseSystemPasswordChar = !chkShow.Checked; };

            btnLogin = new Button()
            {
                Text = "ĐĂNG NHẬP",
                Location = new Point(150, 190),
                Width = 180,
                Height = 40,
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            this.AcceptButton = btnLogin;
            this.Controls.AddRange(new Control[] { title, lblUser, txtUsername, lblPass, txtPassword, chkShow, btnLogin });
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Tên đăng nhập không được để trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Mật khẩu không được để trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }
            return true;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            TaiKhoanBLL bll = new TaiKhoanBLL();

            try
            {
                string message;
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                string role = bll.DangNhap(username, password, out message);

                if (role != null)
                {
                    using (var db = new QuanLyCafeContext())
                    {
                        var user = db.TaiKhoan.FirstOrDefault(x => x.TenDangNhap == username);
                        if (user != null)
                        {
                            Session.CurrentEmployeeId = user.Id;
                            Session.CurrentFullName = !string.IsNullOrEmpty(user.HoTen) ? user.HoTen : username;
                            Session.CurrentRole = role;

                            // ĐÃ BỎ MESSAGEBOX THÔNG BÁO THÀNH CÔNG
                            // (không hiển thị gì cả, vào thẳng main)
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản!", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    frmMain f = new frmMain(role);
                    this.Hide();

                    f.FormClosed += (s, ev) => {
                        Session.CurrentEmployeeId = 0;
                        Session.CurrentFullName = string.Empty;
                        Session.CurrentRole = string.Empty;
                        this.txtPassword.Clear();
                        this.txtUsername.Focus();
                        this.Show();
                    };

                    f.Show();
                }
                else
                {
                    MessageBox.Show(message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối hệ thống: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
    }
}