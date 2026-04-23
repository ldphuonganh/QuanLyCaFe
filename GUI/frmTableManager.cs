using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using BLL;
using DAL.Models;

namespace QuanLyCaFe.GUI
{
    public class frmTableManager : Form
    {
        private BanBLL bll = new BanBLL();
        private DataGridView dgv;
        private TextBox txtId, txtTen, txtKhu, txtSearch;
        private Button btnAdd, btnEdit, btnHide, btnDeleteVinhVien;
        private bool isPlaceholder = true;

        public frmTableManager()
        {
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Quản lý danh mục bàn";
            this.Size = new Size(1150, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // 1. Tiêu đề
            Label lblHeader = new Label
            {
                Text = "QUẢN LÝ BÀN",
                Dock = DockStyle.Top,
                Height = 70,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            // 2. Panel bên trái - Nhập liệu & Nút bấm
            Panel pnlLeft = new Panel { Dock = DockStyle.Left, Width = 350, Padding = new Padding(25), BackColor = Color.FromArgb(245, 245, 245) };

            txtId = new TextBox { Width = 260, ReadOnly = true, BackColor = Color.FromArgb(224, 224, 224) };
            txtTen = new TextBox { Width = 260, Font = new Font("Segoe UI", 11) };
            txtKhu = new TextBox { Width = 260, Font = new Font("Segoe UI", 11) };

            AddLabelAndControl(pnlLeft, "Mã bàn (Hệ thống):", txtId, 20);
            AddLabelAndControl(pnlLeft, "Tên bàn:", txtTen, 90);
            AddLabelAndControl(pnlLeft, "Vị trí / Khu vực:", txtKhu, 160);

            // Giữ nguyên 4 nút như ảnh bạn cung cấp
            btnAdd = CreateBtn("Thêm mới", 240, Color.FromArgb(40, 167, 69));
            btnEdit = CreateBtn("Cập nhật", 295, Color.FromArgb(255, 193, 7));
            btnHide = CreateBtn("Ẩn bàn (Giấu đi)", 350, Color.FromArgb(108, 117, 125));
            btnDeleteVinhVien = CreateBtn("Xóa vĩnh viễn", 405, Color.FromArgb(220, 53, 69));

            pnlLeft.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnHide, btnDeleteVinhVien });

            // 3. Panel bên phải - Tìm kiếm & Danh sách
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            Label lblSearch = new Label { Text = "🔍 Tìm bàn:", Location = new Point(15, 15), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtSearch = new TextBox
            {
                Location = new Point(100, 12),
                Width = 450,
                Font = new Font("Segoe UI", 11, FontStyle.Italic),
                Text = "Nhập tên bàn hoặc khu vực để tìm...",
                ForeColor = Color.Gray
            };

            // Logic xử lý Placeholder cho ô tìm kiếm
            txtSearch.Enter += (s, e) => {
                if (isPlaceholder)
                {
                    isPlaceholder = false;
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                    txtSearch.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                }
            };
            txtSearch.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    isPlaceholder = true;
                    txtSearch.Text = "Nhập tên bàn hoặc khu vực để tìm...";
                    txtSearch.ForeColor = Color.Gray;
                    txtSearch.Font = new Font("Segoe UI", 11, FontStyle.Italic);
                }
            };
            txtSearch.TextChanged += (s, e) => {
                if (!isPlaceholder) LoadData(txtSearch.Text);
            };

            dgv = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(750, 600),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None
            };

            // Sự kiện Click chọn dòng trên GridView
            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    var row = dgv.Rows[e.RowIndex];
                    txtId.Text = row.Cells["Id"].Value.ToString();
                    txtTen.Text = row.Cells["TenBan"].Value.ToString();
                    txtKhu.Text = row.Cells["KhuVuc"].Value.ToString();

                    // Tự động đổi tên nút Ẩn thành Khôi phục nếu bàn đó đang ở trạng thái Ẩn
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    if (trangThai == "Ẩn")
                    {
                        btnHide.Text = "Khôi phục bàn";
                        btnHide.BackColor = Color.FromArgb(0, 123, 255); // Đổi sang màu xanh dương cho nút khôi phục
                    }
                    else
                    {
                        btnHide.Text = "Ẩn bàn (Giấu đi)";
                        btnHide.BackColor = Color.FromArgb(108, 117, 125); // Màu xám mặc định
                    }
                }
            };

            pnlRight.Controls.AddRange(new Control[] { lblSearch, txtSearch, dgv });

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
            this.Controls.Add(lblHeader);

            // --- LOGIC XỬ LÝ NÚT BẤM ---

            // 1. Thêm mới
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên bàn!");
                    return;
                }
                if (bll.ThemBan(txtTen.Text, txtKhu.Text))
                {
                    LoadData();
                    ClearTxt();
                    MessageBox.Show("Thêm bàn mới thành công!");
                }
            };

            // 2. Cập nhật
            btnEdit.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtId.Text)) return;
                if (bll.SuaBan(int.Parse(txtId.Text), txtTen.Text, txtKhu.Text))
                {
                    LoadData();
                    MessageBox.Show("Cập nhật thông tin thành công!");
                }
            };

            // 3. Ẩn bàn / Khôi phục bàn
            btnHide.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtId.Text)) return;

                string trangThaiHienTai = dgv.CurrentRow.Cells["TrangThai"].Value.ToString();
                string trangThaiMoi = (trangThaiHienTai == "Ẩn") ? "Trống" : "Ẩn";
                string thongBao = (trangThaiMoi == "Ẩn") ? "Bạn muốn ẩn bàn này khỏi sơ đồ bán hàng?" : "Bạn muốn hiện lại bàn này lên sơ đồ?";

                if (MessageBox.Show(thongBao, "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (bll.SuaBan(int.Parse(txtId.Text), txtTen.Text, txtKhu.Text, trangThaiMoi))
                    {
                        LoadData();
                        MessageBox.Show("Đã cập nhật trạng thái bàn!");
                    }
                }
            };

            // 4. Xóa vĩnh viễn (Xóa khỏi Database)
            btnDeleteVinhVien.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtId.Text)) return;
                var res = MessageBox.Show("Xóa vĩnh viễn sẽ mất mọi dữ liệu liên quan đến bàn này. Tiếp tục?", "Cảnh báo nguy hiểm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.Yes)
                {
                    if (bll.XoaBan(int.Parse(txtId.Text)))
                    {
                        LoadData();
                        ClearTxt();
                        MessageBox.Show("Đã xóa vĩnh viễn bàn!");
                    }
                    else
                    {
                        MessageBox.Show("Không thể xóa vì bàn này đang có lịch sử hóa đơn!");
                    }
                }
            };
        }

        private void LoadData(string keyword = "")
        {
            try
            {
                var fullData = bll.LayDanhSachBan();

                // LUÔN HIỆN TẤT CẢ (Kể cả bàn có trạng thái Ẩn)
                var filteredData = fullData
                    .Where(t => string.IsNullOrEmpty(keyword) ||
                                t.TenBan.ToLower().Contains(keyword.ToLower()) ||
                                t.KhuVuc.ToLower().Contains(keyword.ToLower()))
                    .Select((t, index) => new {
                        STT = index + 1,
                        t.Id,
                        t.TenBan,
                        t.KhuVuc,
                        t.TrangThai
                    }).ToList();

                dgv.DataSource = filteredData;

                if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;

                // Hiệu ứng thị giác: Bàn nào bị Ẩn thì làm mờ dòng đó
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells["TrangThai"].Value.ToString() == "Ẩn")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Italic);
                    }
                    else
                    {
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                    }
                }
            }
            catch { }
        }

        private void AddLabelAndControl(Panel p, string lb, Control c, int y)
        {
            p.Controls.Add(new Label { Text = lb, Location = new Point(25, y), AutoSize = true, Font = new Font("Segoe UI", 10) });
            c.Location = new Point(25, y + 25);
            p.Controls.Add(c);
        }

        private Button CreateBtn(string t, int y, Color c)
        {
            return new Button
            {
                Text = t,
                Location = new Point(25, y),
                Size = new Size(260, 40),
                BackColor = c,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void ClearTxt()
        {
            txtId.Clear(); txtTen.Clear(); txtKhu.Clear();
            btnHide.Text = "Ẩn bàn (Giấu đi)";
            btnHide.BackColor = Color.FromArgb(108, 117, 125);
        }
    }
}