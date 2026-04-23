using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DAL;
using QuanLyCaFe.GUI;

namespace GUI
{
    public class frmMain : Form
    {
        Panel pnlSidebar;
        Panel pnlContent;
        Button btnCurrentActive;
        private string userRole;
        private Form activeForm = null;

        public frmMain(string role)
        {
            this.userRole = string.IsNullOrEmpty(role) ? "Nhân viên" : role;

            this.Text = "COFFEE MANAGER - " + (IsAdmin() ? "Hệ thống Quản trị" : "Phục vụ");
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1200, 750);
            this.Icon = SystemIcons.Application;

            // TẮT AUTO SCALE TOÀN APP ĐỂ GIỮ GIAO DIỆN CHUẨN
            this.AutoScaleMode = AutoScaleMode.None;

            pnlSidebar = new Panel();
            pnlSidebar.Width = 260;
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.BackColor = Color.FromArgb(52, 58, 64);
            pnlSidebar.AutoScroll = true;

            pnlContent = new Panel();
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = Color.White;

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);

            BuildSidebarLayout();

            // Tự động căn chỉnh form con khi form chính thay đổi kích thước
            pnlContent.Resize += (s, e) =>
            {
                if (activeForm != null)
                {
                    activeForm.Bounds = pnlContent.ClientRectangle;
                }
            };

            // Khi vừa mở máy, tự động nhấn vào nút "Sơ đồ bàn"
            this.Load += (s, e) => {
                Control[] found = pnlSidebar.Controls.Find("btnTableLayout", true);
                if (found.Length > 0 && found[0] is Button btn)
                {
                    btn.PerformClick();
                }
                else
                {
                    OpenForm(new frmTableLayout());
                }
            };
        }

        private bool IsAdmin()
        {
            return userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                   userRole.Equals("Quản trị", StringComparison.OrdinalIgnoreCase);
        }

        private void BuildSidebarLayout()
        {
            pnlSidebar.Controls.Clear();

            // Phần chân Sidebar (Version)
            Panel pnlBottom = new Panel { Height = 60, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(52, 58, 64) };
            Label lblVer = new Label { Text = "v2.0.26 Standard", ForeColor = Color.DimGray, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            pnlBottom.Controls.Add(lblVer);
            pnlSidebar.Controls.Add(pnlBottom);

            // Các nút Menu chức năng (Thêm từ dưới lên do dùng Dock.Top)
            if (IsAdmin()) AddMenuButton("btnDashboard", "📈  Dashboard", () => OpenForm(new frmThongKe()));
            if (IsAdmin()) AddMenuButton("btnAccount", "👤  Quản lý tài khoản", () => OpenForm(new frmAccount()));
            if (IsAdmin()) AddMenuButton("btnTable", "🪑  Quản lý bàn", () => OpenForm(new frmTableManager()));
            if (IsAdmin()) AddMenuButton("btnDrink", "☕  Quản lý đồ uống", () => OpenForm(new frmDoUong()));
            if (IsAdmin()) AddMenuButton("btnCategory", "📚  Quản lý loại đồ uống", () => OpenForm(new frmCategory()));

            AddMenuButton("btnCustomer", "👥  Quản lý khách hàng", () => OpenForm(new frmCustomer()));
            AddMenuButton("btnTableLayout", "🪟  Sơ đồ Bàn", () => OpenForm(new frmTableLayout()));

            // KHU VỰC THÔNG TIN NGƯỜI DÙNG (USER PROFILE)
            Panel pnlUser = new Panel { Height = 120, Dock = DockStyle.Top, BackColor = Color.FromArgb(61, 70, 77), Padding = new Padding(0, 10, 0, 0) };

            // ĐÃ SỬA: dùng Session thay vì frmLogin
            string displayName = string.IsNullOrEmpty(Session.CurrentFullName) ? userRole : Session.CurrentFullName;

            Label lblWelcome = new Label
            {
                Text = "Xin chào, " + displayName,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(240, 30),
                Location = new Point(10, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblRole = new Label
            {
                Text = "Quyền: " + userRole,
                ForeColor = Color.DarkGray,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                Size = new Size(240, 20),
                Location = new Point(10, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnLogout = new Button
            {
                Text = "Đăng xuất",
                Size = new Size(100, 32),
                Location = new Point(80, 65),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Orange,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 8, FontStyle.Bold)
            };

            btnLogout.FlatAppearance.BorderColor = Color.Orange;
            btnLogout.Click += (s, e) => {
                if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    this.Close();
            };

            pnlUser.Controls.AddRange(new Control[] { lblWelcome, lblRole, btnLogout });
            pnlSidebar.Controls.Add(pnlUser);

            // LOGO ỨNG DỤNG
            Panel pnlLogo = new Panel { Height = 100, Dock = DockStyle.Top, BackColor = Color.FromArgb(243, 156, 18) };
            Label lblLogo = new Label
            {
                Text = "☕ COFFEE\nMANAGER",
                ForeColor = Color.FromArgb(44, 62, 80),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlLogo.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(pnlLogo);
        }

        private void AddMenuButton(string name, string text, Action action)
        {
            Button btn = new Button
            {
                Name = name,
                Text = "    " + text,
                Height = 55,
                Dock = DockStyle.Top,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(210, 214, 222),
                BackColor = Color.FromArgb(52, 58, 64),
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                Padding = new Padding(15, 0, 0, 0)
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 80, 87);

            btn.Click += (s, e) =>
            {
                if (btnCurrentActive != null)
                {
                    btnCurrentActive.BackColor = Color.FromArgb(52, 58, 64);
                    btnCurrentActive.ForeColor = Color.FromArgb(210, 214, 222);
                }

                btn.BackColor = Color.FromArgb(0, 123, 255);
                btn.ForeColor = Color.White;
                btnCurrentActive = btn;

                action();
            };

            pnlSidebar.Controls.Add(btn);
        }

        // Hàm mở Form con lồng vào Panel chính
        public void OpenForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
            }
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }
    }
}