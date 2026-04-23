using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq; // Thư viện dùng .Select và .Where
using BLL;
using DAL;

namespace GUI
{
    public partial class frmCustomer : Form
    {
        KhachHangBLL bll = new KhachHangBLL();
        DataGridView dgvCustomer;
        TextBox txtHoTen, txtSDT, txtSearch;
        Button btnAdd, btnEdit, btnDelete, btnClear;
        int selectedId = -1;
        bool isPlaceholder = true;

        public frmCustomer()
        {
            InitializeModernUI();
            LoadData();
        }

        private void InitializeModernUI()
        {
            // Cấu hình Form chính
            this.Text = "Hệ thống quản lý - Quản lý khách hàng";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // 1. Tiêu đề phía trên
            Label lblHeader = new Label
            {
                Text = "QUẢN LÝ KHÁCH HÀNG",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 2. Panel bên trái - Nhập liệu
            Panel pnlInput = new Panel { Dock = DockStyle.Left, Width = 400, Padding = new Padding(20) };

            int startY = 20;
            int spacing = 80;

            Label lbl1 = new Label { Text = "Họ và tên khách hàng:", Location = new Point(20, startY), AutoSize = true, Font = new Font("Arial", 10) };
            txtHoTen = new TextBox { Location = new Point(20, startY + 25), Width = 340, Font = new Font("Arial", 11) };

            Label lbl2 = new Label { Text = "Số điện thoại:", Location = new Point(20, startY + spacing), AutoSize = true, Font = new Font("Arial", 10) };
            txtSDT = new TextBox { Location = new Point(20, startY + spacing + 25), Width = 340, Font = new Font("Arial", 11) };

            // 3. Hệ thống nút bấm
            btnAdd = new Button
            {
                Text = "Thêm mới",
                Location = new Point(20, 230),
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
                Location = new Point(200, 230),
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
                Text = "Xóa khách hàng",
                Location = new Point(20, 290),
                Width = 340,
                Height = 45,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnDelete.FlatAppearance.BorderSize = 0;

            btnClear = new Button
            {
                Text = "Làm mới dữ liệu",
                Location = new Point(20, 350),
                Width = 340,
                Height = 45,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnClear.FlatAppearance.BorderSize = 0;

            pnlInput.Controls.AddRange(new Control[] { lbl1, txtHoTen, lbl2, txtSDT, btnAdd, btnEdit, btnDelete, btnClear });

            // 4. Panel bên phải chứa Ô tìm kiếm và GridView
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 20, 20) };

            // Ô tìm kiếm hiện đại
            txtSearch = new TextBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                ForeColor = Color.Gray,
                Text = "🔍 Nhập tên hoặc số điện thoại để tìm kiếm...",
                Height = 35
            };

            // Hiệu ứng Placeholder cho ô tìm kiếm
            txtSearch.Enter += (s, e) => {
                if (isPlaceholder)
                {
                    isPlaceholder = false;
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                    txtSearch.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                }
            };

            txtSearch.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    isPlaceholder = true;
                    txtSearch.ForeColor = Color.Gray;
                    txtSearch.Font = new Font("Segoe UI", 12, FontStyle.Italic);
                    txtSearch.Text = "🔍 Nhập tên hoặc số điện thoại để tìm kiếm...";
                }
            };

            // Sự kiện tìm kiếm ngay khi gõ
            txtSearch.TextChanged += (s, e) => {
                if (!isPlaceholder) LoadData(txtSearch.Text.Trim());
            };

            dgvCustomer = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 35 },
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                Margin = new Padding(0, 10, 0, 0)
            };

            pnlRight.Controls.Add(dgvCustomer);
            pnlRight.Controls.Add(new Label { Dock = DockStyle.Top, Height = 10 }); // Khoảng cách nhỏ
            pnlRight.Controls.Add(txtSearch);

            // Sự kiện Click chọn dòng
            dgvCustomer.CellClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    var selectedItem = dgvCustomer.Rows[e.RowIndex].DataBoundItem;
                    if (selectedItem != null)
                    {
                        dynamic item = selectedItem;
                        selectedId = item.Id;
                        txtHoTen.Text = item.HoTen;
                        txtSDT.Text = item.SoDienThoai;
                    }
                }
            };

            // --- XỬ LÝ SỰ KIỆN NÚT BẤM ---
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên khách hàng!");
                    return;
                }
                string msg;
                if (bll.Them(txtHoTen.Text.Trim(), txtSDT.Text.Trim(), out msg))
                {
                    LoadData();
                    ClearForm();
                }
                MessageBox.Show(msg);
            };

            btnEdit.Click += (s, e) => {
                if (selectedId == -1)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                    return;
                }
                string msg;
                if (bll.Sua(selectedId, txtHoTen.Text.Trim(), txtSDT.Text.Trim(), out msg))
                {
                    LoadData();
                }
                MessageBox.Show(msg);
            };

            btnDelete.Click += (s, e) => {
                if (selectedId == -1) return;
                if (MessageBox.Show($"Xóa khách hàng '{txtHoTen.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    string msg;
                    if (bll.Xoa(selectedId, out msg))
                    {
                        LoadData();
                        ClearForm();
                    }
                    MessageBox.Show(msg);
                }
            };

            btnClear.Click += (s, e) => {
                ClearForm();
                txtSearch.Text = isPlaceholder ? txtSearch.Text : ""; // Giữ placeholder nếu đang bật
                LoadData();
            };

            // Thêm vào Form
            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlInput);
            this.Controls.Add(lblHeader);
        }

        void LoadData(string keyword = "")
        {
            try
            {
                var originalList = bll.LayDanhSach();

                // Lọc dữ liệu dựa trên từ khóa (Tên hoặc SĐT)
                var filteredList = originalList.Where(x =>
                    string.IsNullOrEmpty(keyword) ||
                    x.HoTen.ToLower().Contains(keyword.ToLower()) ||
                    x.SoDienThoai.Contains(keyword)
                ).ToList();

                // BIẾN ĐỔI DỮ LIỆU: Thêm STT, giữ Id ẩn
                var displayList = filteredList.Select((item, index) => new {
                    STT = index + 1,
                    item.Id,
                    HoTen = item.HoTen,
                    SoDienThoai = item.SoDienThoai
                }).ToList();

                dgvCustomer.DataSource = displayList;

                if (dgvCustomer.Columns.Contains("Id")) dgvCustomer.Columns["Id"].Visible = false;

                if (dgvCustomer.Columns.Contains("STT"))
                {
                    dgvCustomer.Columns["STT"].HeaderText = "STT";
                    dgvCustomer.Columns["STT"].FillWeight = 30; // Nhỏ lại
                }
                if (dgvCustomer.Columns.Contains("HoTen")) dgvCustomer.Columns["HoTen"].HeaderText = "Họ tên khách hàng";
                if (dgvCustomer.Columns.Contains("SoDienThoai")) dgvCustomer.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            }
            catch { }
        }

        void ClearForm()
        {
            txtHoTen.Clear();
            txtSDT.Clear();
            selectedId = -1;
            txtHoTen.Focus();
        }
    }
}