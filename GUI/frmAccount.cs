using System;
using System.Drawing;
using System.Windows.Forms;
using BLL; // Sử dụng tầng BLL mới
using DAL; // Sử dụng các đối tượng từ DAL (như TaiKhoan)

namespace GUI
{
    public partial class frmAccount : Form
    {
        // Khởi tạo BLL
        TaiKhoanBLL bll = new TaiKhoanBLL();

        private DataGridView dgvAccount;
        private TextBox txtUsername, txtFullName, txtPassword;
        private ComboBox cbRole;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh;

        public frmAccount()
        {
            InitializeModernUI();
            LoadData();
        }

        private void InitializeModernUI()
        {
            // Cấu hình Form chính
            this.Text = "Hệ thống quản lý - Quản lý tài khoản";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // 1. Tiêu đề phía trên
            Label lblHeader = new Label
            {
                Text = "QUẢN LÝ TÀI KHOẢN",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 2. Panel bên trái - Nhập liệu
            Panel pnlInput = new Panel { Dock = DockStyle.Left, Width = 400, Padding = new Padding(20) };

            int startY = 20;
            int spacing = 65;

            Label l1 = new Label { Text = "Tên đăng nhập:", Location = new Point(20, startY), AutoSize = true, Font = new Font("Arial", 10) };
            txtUsername = new TextBox { Location = new Point(20, startY + 25), Width = 340, Font = new Font("Arial", 11) };

            Label l2 = new Label { Text = "Họ và tên:", Location = new Point(20, startY + spacing), AutoSize = true, Font = new Font("Arial", 10) };
            txtFullName = new TextBox { Location = new Point(20, startY + spacing + 25), Width = 340, Font = new Font("Arial", 11) };

            Label l3 = new Label { Text = "Mật khẩu:", Location = new Point(20, startY + spacing * 2), AutoSize = true, Font = new Font("Arial", 10) };
            txtPassword = new TextBox { Location = new Point(20, startY + (spacing * 2) + 25), Width = 340, Font = new Font("Arial", 11), UseSystemPasswordChar = true };

            Label l4 = new Label { Text = "Vai trò:", Location = new Point(20, startY + spacing * 3), AutoSize = true, Font = new Font("Arial", 10) };
            cbRole = new ComboBox { Location = new Point(20, startY + (spacing * 3) + 25), Width = 340, Font = new Font("Arial", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            cbRole.Items.AddRange(new string[] { "Nhân viên", "admin" });
            cbRole.SelectedIndex = 0;

            // 3. Hệ thống nút bấm
            btnAdd = new Button
            {
                Text = "Thêm mới",
                Location = new Point(20, 320),
                Width = 160,
                Height = 45,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnAdd.FlatAppearance.BorderSize = 0;

            btnEdit = new Button
            {
                Text = "Cập nhật",
                Location = new Point(200, 320),
                Width = 160,
                Height = 45,
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnEdit.FlatAppearance.BorderSize = 0;

            btnDelete = new Button
            {
                Text = "Xóa tài khoản",
                Location = new Point(20, 380),
                Width = 340,
                Height = 45,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnDelete.FlatAppearance.BorderSize = 0;

            btnRefresh = new Button
            {
                Text = "Làm mới dữ liệu",
                Location = new Point(20, 440),
                Width = 340,
                Height = 45,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnRefresh.FlatAppearance.BorderSize = 0;

            pnlInput.Controls.AddRange(new Control[] { l1, txtUsername, l2, txtFullName, l3, txtPassword, l4, cbRole, btnAdd, btnEdit, btnDelete, btnRefresh });

            // 4. DataGridView
            dgvAccount = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 35 },
                AllowUserToAddRows = false
            };

            dgvAccount.CellClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    // Lấy dữ liệu từ Row hiện tại
                    txtUsername.Text = dgvAccount.Rows[e.RowIndex].Cells["TenDangNhap"].Value?.ToString();
                    txtFullName.Text = dgvAccount.Rows[e.RowIndex].Cells["HoTen"].Value?.ToString();
                    cbRole.Text = dgvAccount.Rows[e.RowIndex].Cells["VaiTro"].Value?.ToString();
                    txtUsername.ReadOnly = true;
                }
            };

            // Sự kiện Click nút bấm
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Tài khoản và Mật khẩu!");
                    return;
                }
                if (bll.Them(txtUsername.Text, txtFullName.Text, cbRole.Text, txtPassword.Text))
                {
                    LoadData();
                    ClearInput();
                }
                else MessageBox.Show("Lỗi: Tài khoản đã tồn tại hoặc lỗi hệ thống!");
            };

            btnEdit.Click += (s, e) => {
                if (bll.Sua(txtUsername.Text, txtFullName.Text, cbRole.Text))
                {
                    LoadData();
                    MessageBox.Show("Cập nhật thành công!");
                }
                else MessageBox.Show("Lỗi: Không thể cập nhật!");
            };

            btnDelete.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtUsername.Text)) return;
                if (MessageBox.Show("Xác nhận xóa tài khoản: " + txtUsername.Text + "?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (bll.Xoa(txtUsername.Text)) { LoadData(); ClearInput(); }
                    else MessageBox.Show("Lỗi khi xóa!");
                }
            };

            btnRefresh.Click += (s, e) => { ClearInput(); LoadData(); };

            this.Controls.Add(dgvAccount);
            this.Controls.Add(pnlInput);
            this.Controls.Add(lblHeader);
        }

        private void ClearInput()
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cbRole.SelectedIndex = 0;
            txtUsername.ReadOnly = false;
        }

        void LoadData()
        {
            try
            {
                // DataSource nhận trực tiếp List từ EF cực tốt
                dgvAccount.DataSource = bll.LayDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
    }
}