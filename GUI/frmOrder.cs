using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DAL.Models;
using System.IO;
using System.Linq;

namespace GUI
{
    public partial class frmOrder : Form
    {
        private int currentTableId;
        private string currentTableName;

        private KhachHangBLL khBLL = new KhachHangBLL();
        private ChiTietHoaDonBLL ctBLL = new ChiTietHoaDonBLL();
        private HoaDonBLL hdBLL = new HoaDonBLL();
        private DoUongBLL duBLL = new DoUongBLL();

        private List<DoUong> fullMenuList = new List<DoUong>();
        private List<KhachHang> customerList = new List<KhachHang>();

        public delegate void UpdateTableHandler();
        public event UpdateTableHandler OnTableUpdated;

        private ComboBox cbCustomer;
        private DataGridView dgvBill;
        private Label lblTongTien;
        private FlowLayoutPanel flpMenu;
        private TextBox txtSearch;

        public frmOrder(int tableId, string tableName)
        {
            this.currentTableId = tableId;
            this.currentTableName = tableName;
            InitializeComponentCustom();
            LoadCustomer();
            LoadMenu();
            LoadBill();
        }

        private void InitializeComponentCustom()
        {
            this.Size = new Size(1300, 850);
            this.Text = "Hệ thống gọi món - " + currentTableName;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);

            TableLayoutPanel tlpMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));

            Panel pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            Panel pnlSearch = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(5) };

            Label lblSearch = new Label { Text = "🔍 Tìm món:", Width = 80, Location = new Point(10, 20), Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold) };
            txtSearch = new TextBox { Width = 350, Location = new Point(100, 18), Font = new System.Drawing.Font("Segoe UI", 11) };
            txtSearch.TextChanged += (s, e) => { FilterMenu(txtSearch.Text); };
            pnlSearch.Controls.AddRange(new Control[] { lblSearch, txtSearch });

            flpMenu = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White, Padding = new Padding(10) };
            pnlLeft.Controls.Add(flpMenu);
            pnlLeft.Controls.Add(pnlSearch);

            Panel pnlBill = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Color.White };
            Label lblKh = new Label { Text = "👤 Khách hàng:", Width = 110, Location = new Point(10, 20), Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold) };
            cbCustomer = new ComboBox { Width = 200, Location = new Point(120, 18), DropDownStyle = ComboBoxStyle.DropDownList, Font = new System.Drawing.Font("Segoe UI", 10) };

            Button btnMoBan = new Button { Text = "MỞ BÀN", Width = 100, Height = 35, Location = new Point(330, 15), BackColor = Color.FromArgb(255, 159, 67), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold) };
            Button btnHuyBan = new Button { Text = "HỦY BÀN", Width = 90, Height = 35, Location = new Point(440, 15), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold) };

            dgvBill = new DataGridView
            {
                Location = new Point(10, 65),
                Size = new Size(530, 520),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(240, 240, 240),
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvBill.CellClick += DgvBill_CellClick;

            lblTongTien = new Label { Text = "Tổng cộng: 0 VNĐ", Dock = DockStyle.Bottom, Height = 60, Font = new System.Drawing.Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(235, 77, 75), TextAlign = ContentAlignment.MiddleRight, Tag = 0.0 };
            Button btnThanhToan = new Button { Text = "THANH TOÁN", Dock = DockStyle.Bottom, Height = 70, BackColor = Color.FromArgb(38, 222, 129), ForeColor = Color.White, Font = new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold), FlatStyle = FlatStyle.Flat };

            // Mở bàn
            btnMoBan.Click += (s, e) => {
                int idHD = hdBLL.LayHoaDonTheoBan(currentTableId);
                if (idHD == -1)
                {
                    int? idKH = GetSelectedCustomerId();
                    hdBLL.TaoHoaDon(currentTableId, idKH);
                    OnTableUpdated?.Invoke();
                    LoadBill();
                    MessageBox.Show($"Đã mở bàn {currentTableName} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else MessageBox.Show("Bàn đang có khách, không thể mở!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            // Hủy bàn
            btnHuyBan.Click += (s, e) => {
                int idHD = hdBLL.LayHoaDonTheoBan(currentTableId);
                if (idHD != -1)
                {
                    if (MessageBox.Show($"Bạn có chắc chắn muốn HỦY và XÓA toàn bộ hóa đơn của {currentTableName} không?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        bool result = hdBLL.XoaHoaDon(idHD, currentTableId);
                        if (result)
                        {
                            MessageBox.Show($"Đã hủy bàn {currentTableName} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            OnTableUpdated?.Invoke();
                            this.Close();
                        }
                        else MessageBox.Show("Lỗi khi hủy bàn, vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else MessageBox.Show("Bàn này đang trống, không thể hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // Cập nhật khách hàng khi chọn
            cbCustomer.SelectedIndexChanged += (s, e) => {
                int idHD = hdBLL.LayHoaDonTheoBan(currentTableId);
                if (idHD != -1)
                {
                    int? idKH = GetSelectedCustomerId();
                    hdBLL.CapNhatKhachHangChoHoaDon(idHD, idKH);
                }
            };

            // Thanh toán
            btnThanhToan.Click += (s, e) => {
                int idHD = hdBLL.LayHoaDonTheoBan(currentTableId);
                double tongTien = Convert.ToDouble(lblTongTien.Tag);

                if (idHD != -1 && dgvBill.Rows.Count > 0)
                {
                    if (Session.CurrentEmployeeId <= 0)
                    {
                        MessageBox.Show("Lỗi: Không xác định được nhân viên đang đăng nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int idNV = Session.CurrentEmployeeId;
                    int? idKH = GetSelectedCustomerId();

                    if (MessageBox.Show($"Xác nhận thanh toán cho {currentTableName}?\nTổng: {tongTien:N0} VNĐ", "Thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        hdBLL.ThanhToan(idHD, tongTien, currentTableId, idNV, idKH);

                        DialogResult dr = MessageBox.Show("Thanh toán thành công!\nBạn có muốn in hóa đơn không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (dr == DialogResult.Yes)
                        {
                            frmBillDetail fBill = new frmBillDetail(idHD, currentTableName);
                            fBill.ShowDialog();
                        }

                        OnTableUpdated?.Invoke();
                        this.Close();
                    }
                }
                else MessageBox.Show("Bàn trống hoặc chưa có món, không thể thanh toán!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            pnlBill.Controls.AddRange(new Control[] { lblKh, cbCustomer, btnMoBan, btnHuyBan, dgvBill, lblTongTien, btnThanhToan });
            tlpMain.Controls.Add(pnlLeft, 0, 0);
            tlpMain.Controls.Add(pnlBill, 1, 0);
            this.Controls.Add(tlpMain);
        }

        private int? GetSelectedCustomerId()
        {
            if (cbCustomer.SelectedIndex <= 0) return null;

            int selectedIndex = cbCustomer.SelectedIndex - 1;
            if (selectedIndex >= 0 && selectedIndex < customerList.Count)
            {
                return customerList[selectedIndex].Id;
            }
            return null;
        }

        private void DisplayMenu(List<DoUong> list)
        {
            flpMenu.Controls.Clear();

            // Lấy đường dẫn thư mục images
            string imageFolderPath = Path.Combine(Application.StartupPath, "images");

            foreach (var item in list)
            {
                Panel pnl = new Panel { Size = new Size(180, 260), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(8), BackColor = Color.White };
                PictureBox pb = new PictureBox { Size = new Size(160, 100), Location = new Point(10, 5), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(240, 240, 240) };

                // ========== SỬA LẠI PHẦN HIỂN THỊ ẢNH ==========
                if (!string.IsNullOrEmpty(item.HinhAnh))
                {
                    // Đường dẫn đầy đủ đến file ảnh trong thư mục images
                    string imagePath = Path.Combine(imageFolderPath, item.HinhAnh);

                    if (File.Exists(imagePath))
                    {
                        try
                        {
                            pb.Image = System.Drawing.Image.FromFile(imagePath);
                            pb.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        catch
                        {
                            pb.Image = null;
                            pb.BackColor = Color.LightGray;
                        }
                    }
                    else
                    {
                        pb.Image = null;
                        pb.BackColor = Color.LightGray;
                    }
                }
                else
                {
                    pb.Image = null;
                    pb.BackColor = Color.LightGray;
                }

                Label lblTen = new Label { Text = item.TenDoUong, Location = new Point(5, 110), Width = 170, TextAlign = ContentAlignment.MiddleCenter, Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold) };
                Label lblGia = new Label { Text = (item.GiaBan ?? 0).ToString("N0") + "đ", Location = new Point(5, 130), Width = 170, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Blue };
                NumericUpDown num = new NumericUpDown { Location = new Point(40, 155), Width = 100, Minimum = 1, Value = 1 };
                TextBox txtNote = new TextBox { Location = new Point(10, 185), Width = 160 };
                Button btnAdd = new Button { Text = "THÊM MÓN", Location = new Point(10, 215), Width = 160, Height = 35, BackColor = Color.FromArgb(9, 132, 227), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold) };

                btnAdd.Click += (s, e) => {
                    int idHD = hdBLL.LayHoaDonTheoBan(currentTableId);
                    if (idHD != -1)
                    {
                        ctBLL.ThemMon(idHD, item.Id, (int)num.Value, txtNote.Text);
                        LoadBill();
                        txtNote.Clear();
                        num.Value = 1;
                        MessageBox.Show($"Đã thêm {item.TenDoUong} vào hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else MessageBox.Show("Vui lòng nhấn 'MỞ BÀN' trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                };

                pnl.Controls.AddRange(new Control[] { pb, lblTen, lblGia, num, txtNote, btnAdd });
                flpMenu.Controls.Add(pnl);
            }
        }
        private void LoadBill()
        {
            int idHD = hdBLL.LayHoaDonTheoBan(currentTableId);
            if (idHD == -1) { dgvBill.DataSource = null; lblTongTien.Text = "Tổng cộng: 0 VNĐ"; lblTongTien.Tag = 0.0; return; }

            var list = ctBLL.LayChiTiet(idHD);

            var displayList = list.Select(p => new {
                p.Id,
                TenMon = p.IdDoUongNavigation?.TenDoUong ?? "N/A",
                SoLuong = p.SoLuong ?? 0,
                Gia = (p.IdDoUongNavigation?.GiaBan ?? 0),
                ThanhTien = (p.SoLuong ?? 0) * (p.IdDoUongNavigation?.GiaBan ?? 0),
                GhiChu = p.GhiChu
            }).ToList();

            dgvBill.DataSource = displayList;

            if (dgvBill.Columns["Id"] != null) dgvBill.Columns["Id"].Visible = false;
            if (dgvBill.Columns["Gia"] != null) dgvBill.Columns["Gia"].DefaultCellStyle.Format = "N0";
            if (dgvBill.Columns["ThanhTien"] != null) dgvBill.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            if (dgvBill.Columns["Xoa"] == null)
            {
                DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn
                {
                    Name = "Xoa",
                    Text = "❌",
                    UseColumnTextForButtonValue = true,
                    HeaderText = "Xóa",
                    Width = 40
                };
                dgvBill.Columns.Add(btnXoa);
            }

            decimal tong = (decimal)displayList.Sum(p => p.ThanhTien);
            lblTongTien.Text = "Tổng cộng: " + tong.ToString("N0") + " VNĐ";
            lblTongTien.Tag = (double)tong;
        }

        private void FilterMenu(string text)
        {
            var filtered = fullMenuList.Where(x => x.TenDoUong.ToLower().Contains(text.ToLower())).ToList();
            DisplayMenu(filtered);
        }

        private void LoadMenu()
        {
            fullMenuList = duBLL.LayDanhSachDoUong();
            DisplayMenu(fullMenuList);
        }

        private void LoadCustomer()
        {
            customerList = khBLL.LayDanhSach();

            cbCustomer.Items.Clear();
            cbCustomer.Items.Add("-- Khách vãng lai --");

            foreach (var kh in customerList)
            {
                cbCustomer.Items.Add(kh.HoTen);
            }

            cbCustomer.SelectedIndex = 0;
        }

        private void DgvBill_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBill.Columns[e.ColumnIndex].Name == "Xoa")
            {
                int idCT = (int)dgvBill.Rows[e.RowIndex].Cells["Id"].Value;
                if (MessageBox.Show("Xóa món này khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    ctBLL.XoaMon(idCT);
                    LoadBill();
                    MessageBox.Show("Đã xóa món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            OnTableUpdated?.Invoke();
            base.OnFormClosing(e);
        }
    }
}