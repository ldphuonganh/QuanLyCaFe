using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using BLL;
using DAL;

namespace GUI
{
    public class frmCategory : Form
    {
        LoaiDoUongBLL bll = new LoaiDoUongBLL();
        DataGridView dgv;
        TextBox txtId, txtTen, txtSearch;
        Button btnAdd, btnEdit, btnDelete, btnRefresh;
        bool isPlaceholder = true;

        public frmCategory()
        {
            InitializeModernUI();
            LoadData();
        }

        private void InitializeModernUI()
        {
            // Cấu hình Form chính
            this.Text = "Hệ thống quản lý - Quản lý loại đồ uống";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // 1. Tiêu đề phía trên
            Label lblHeader = new Label
            {
                Text = "QUẢN LÝ LOẠI ĐỒ UỐNG",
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

            Label l1 = new Label { Text = "Mã loại (ID):", Location = new Point(20, startY), AutoSize = true, Font = new Font("Arial", 10) };
            txtId = new TextBox { Location = new Point(20, startY + 25), Width = 340, Font = new Font("Arial", 11), ReadOnly = true, BackColor = Color.FromArgb(240, 240, 240) };

            Label l2 = new Label { Text = "Tên loại đồ uống:", Location = new Point(20, startY + spacing), AutoSize = true, Font = new Font("Arial", 10) };
            txtTen = new TextBox { Location = new Point(20, startY + spacing + 25), Width = 340, Font = new Font("Arial", 11) };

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
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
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
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEdit.FlatAppearance.BorderSize = 0;

            btnDelete = new Button
            {
                Text = "Xóa loại",
                Location = new Point(20, 290),
                Width = 340,
                Height = 45,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;

            btnRefresh = new Button
            {
                Text = "Làm mới dữ liệu",
                Location = new Point(20, 350),
                Width = 340,
                Height = 45,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;

            pnlInput.Controls.AddRange(new Control[] { l1, txtId, l2, txtTen, btnAdd, btnEdit, btnDelete, btnRefresh });

            // 4. Panel bên phải chứa Ô tìm kiếm và GridView
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 20, 20) };

            txtSearch = new TextBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                ForeColor = Color.Gray,
                Text = "🔍 Tìm theo mã hoặc tên loại đồ uống...",
                Height = 35
            };

            // Logic Placeholder cho ô tìm kiếm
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
                    txtSearch.Text = "🔍 Tìm theo mã hoặc tên loại đồ uống...";
                    txtSearch.ForeColor = Color.Gray;
                    txtSearch.Font = new Font("Segoe UI", 12, FontStyle.Italic);
                }
            };
            txtSearch.TextChanged += (s, e) => {
                if (!isPlaceholder) LoadData(txtSearch.Text.Trim());
            };

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 35 },
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };

            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    txtId.Text = dgv.Rows[e.RowIndex].Cells["Mã số"].Value?.ToString();
                    txtTen.Text = dgv.Rows[e.RowIndex].Cells["Tên loại đồ uống"].Value?.ToString();
                }
            };

            pnlRight.Controls.Add(dgv);
            pnlRight.Controls.Add(new Label { Dock = DockStyle.Top, Height = 10 });
            pnlRight.Controls.Add(txtSearch);

            // --- XỬ LÝ SỰ KIỆN ---
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên loại đồ uống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (bll.ThemLoai(txtTen.Text.Trim()))
                {
                    MessageBox.Show("Thêm thành công!", "Thông báo");
                    LoadData(); ClearInput();
                }
            };

            btnEdit.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Vui lòng chọn loại cần sửa!");
                    return;
                }
                if (bll.SuaLoai(int.Parse(txtId.Text), txtTen.Text.Trim()))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    LoadData();
                }
            };

            btnDelete.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtId.Text)) return;
                if (MessageBox.Show($"Xóa loại '{txtTen.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (bll.XoaLoai(int.Parse(txtId.Text)))
                    {
                        LoadData();
                        ClearInput();
                    }
                    else
                    {
                        MessageBox.Show("Không thể xóa loại này (có thể do đang chứa đồ uống)!");
                    }
                }
            };

            btnRefresh.Click += (s, e) => {
                ClearInput();
                txtSearch.Text = isPlaceholder ? txtSearch.Text : "";
                LoadData();
            };

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlInput);
            this.Controls.Add(lblHeader);
        }

        void LoadData(string keyword = "")
        {
            try
            {
                var originalList = bll.LayDanhSachLoai();

                // Lọc dữ liệu theo từ khóa (Mã số hoặc Tên loại)
                var filteredList = originalList.Where(x =>
                    string.IsNullOrEmpty(keyword) ||
                    x.Id.ToString().Contains(keyword) ||
                    x.TenLoai.ToLower().Contains(keyword.ToLower())
                ).ToList();

                // Hiển thị dữ liệu không dùng dấu gạch dưới
                var data = filteredList.Select(x => new {
                    Mã_số = x.Id,
                    Tên_loại_đồ_uống = x.TenLoai
                }).ToList();

                dgv.DataSource = data;

                // Thay đổi tiêu đề cột trực tiếp để bỏ dấu gạch dưới hoàn toàn
                if (dgv.Columns.Contains("Mã_số")) dgv.Columns["Mã_số"].HeaderText = "Mã số";
                if (dgv.Columns.Contains("Tên_loại_đồ_uống")) dgv.Columns["Tên_loại_đồ_uống"].HeaderText = "Tên loại đồ uống";
            }
            catch { }
        }

        void ClearInput()
        {
            txtId.Clear();
            txtTen.Clear();
            txtTen.Focus();
        }
    }
}