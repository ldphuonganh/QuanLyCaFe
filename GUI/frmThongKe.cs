using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;
using System.Linq;
using System.Data.Entity;
using DAL.Models;

namespace GUI
{
    public class frmThongKe : Form
    {
        private QuanLyCafeContext db = new QuanLyCafeContext();
        private DataGridView dgvNhanVien, dgvLichSu, dgvTopMon;
        private Label lblTongDoanhThu, lblSoDon;
        private DateTimePicker dtpFrom, dtpTo;
        private System.Windows.Forms.DataVisualization.Charting.Chart trendChart;

        private int? currentFilterNhanVienId = null;

        public frmThongKe()
        {
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.AutoScaleMode = AutoScaleMode.None;

            InitializeComponentCustom();

            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpTo.Value = DateTime.Now;

            this.Load += (s, e) => LoadDataEF(dtpFrom.Value, dtpTo.Value);
        }

        private void InitializeComponentCustom()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);

            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(10)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel pnlHeader = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            Label lblTitle = new Label { Text = "BÁO CÁO & THỐNG KÊ", Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(15, 15), AutoSize = true };

            Label lblFrom = new Label { Text = "Từ ngày:", Location = new Point(300, 22), AutoSize = true };
            dtpFrom = new DateTimePicker { Location = new Point(365, 18), Width = 110, Format = DateTimePickerFormat.Short };

            Label lblTo = new Label { Text = "Đến ngày:", Location = new Point(490, 22), AutoSize = true };
            dtpTo = new DateTimePicker { Location = new Point(560, 18), Width = 110, Format = DateTimePickerFormat.Short };

            Button btnView = new Button { Text = "Lọc dữ liệu", Location = new Point(690, 15), Size = new Size(110, 32), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnView.Click += (s, e) => {
                currentFilterNhanVienId = null;
                LoadDataEF(dtpFrom.Value, dtpTo.Value);
            };

            Button btnExcel = new Button { Text = "Xuất Excel", Location = new Point(810, 15), Size = new Size(110, 32), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnExcel.Click += (s, e) => ExportToExcel(dgvLichSu);

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblFrom, dtpFrom, lblTo, dtpTo, btnView, btnExcel });
            mainLayout.Controls.Add(pnlHeader, 0, 0);

            TableLayoutPanel tlpStats = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            lblTongDoanhThu = CreateStatCard(tlpStats, "💰 TỔNG DOANH THU", "0 VNĐ", Color.FromArgb(231, 76, 60), 0);
            lblSoDon = CreateStatCard(tlpStats, "🧾 TỔNG ĐƠN HÀNG", "0", Color.FromArgb(52, 152, 219), 1);
            mainLayout.Controls.Add(tlpStats, 0, 1);

            GroupBox gbChart = new GroupBox { Text = "📈 BIỂU ĐỒ XU HƯỚNG DOANH THU", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.White };
            trendChart = new System.Windows.Forms.DataVisualization.Charting.Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            trendChart.ChartAreas.Add(new ChartArea("MainArea") { BackColor = Color.Transparent });
            trendChart.Legends.Add(new Legend("Default") { Docking = Docking.Bottom });
            gbChart.Controls.Add(trendChart);
            mainLayout.Controls.Add(gbChart, 0, 2);

            TableLayoutPanel tlpGrids = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            tlpGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tlpGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));

            dgvTopMon = CreateTable(tlpGrids, "🔥 TOP 5 MÓN BÁN CHẠY", 0, 0);
            dgvNhanVien = CreateTable(tlpGrids, "👤 DOANH SỐ NHÂN VIÊN (Click vào tên để lọc)", 1, 0);
            dgvLichSu = CreateTable(tlpGrids, "📋 LỊCH SỬ GIAO DỊCH (Double-click để xem chi tiết)", 0, 1, 2);

            dgvNhanVien.CellClick += DgvNhanVien_CellClick;
            dgvLichSu.CellDoubleClick += DgvLichSu_CellDoubleClick;

            mainLayout.Controls.Add(tlpGrids, 0, 3);
            this.Controls.Add(mainLayout);
        }

        private void DgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string tenNV = dgvNhanVien.Rows[e.RowIndex].Cells["Nhân_Viên"].Value.ToString();
                var nv = db.TaiKhoan.FirstOrDefault(t => t.HoTen == tenNV);
                if (nv != null)
                    currentFilterNhanVienId = nv.Id;
                else if (tenNV == "Hệ thống")
                    currentFilterNhanVienId = -1;
                LoadDataEF(dtpFrom.Value, dtpTo.Value);
            }
        }

        private Label CreateStatCard(TableLayoutPanel parent, string title, string val, Color color, int col)
        {
            Panel p = new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = new Padding(5) };
            Label lblT = new Label { Text = title, ForeColor = Color.White, Dock = DockStyle.Top, Height = 35, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            Label lblV = new Label { Text = val, ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 20, FontStyle.Bold) };
            p.Controls.Add(lblV); p.Controls.Add(lblT);
            parent.Controls.Add(p, col, 0);
            return lblV;
        }

        private DataGridView CreateTable(TableLayoutPanel parent, string title, int col, int row, int colSpan = 1)
        {
            GroupBox gb = new GroupBox { Text = title, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9, FontStyle.Bold), BackColor = Color.White, Margin = new Padding(5) };
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            gb.Controls.Add(dgv);
            parent.Controls.Add(gb, col, row);
            if (colSpan > 1) parent.SetColumnSpan(gb, colSpan);
            return dgv;
        }

        private void LoadDataEF(DateTime from, DateTime to)
        {
            try
            {
                DateTime start = from.Date;
                DateTime end = to.Date.AddDays(1).AddTicks(-1);

                var allHD = db.HoaDon
                    .Where(h => h.TrangThai == "Đã thanh toán" && h.NgayThanhToan != null && h.NgayThanhToan >= start && h.NgayThanhToan <= end)
                    .ToList();

                var filteredHD = allHD.AsEnumerable();
                if (currentFilterNhanVienId == -1)
                    filteredHD = filteredHD.Where(h => h.IdNhanVien == null);
                else if (currentFilterNhanVienId.HasValue && currentFilterNhanVienId.Value > 0)
                    filteredHD = filteredHD.Where(h => h.IdNhanVien == currentFilterNhanVienId.Value);

                var listHD = filteredHD.ToList();

                // Tổng doanh thu và số đơn
                decimal tongDT = (decimal)(listHD.Sum(h => h.TongTien) ?? 0);
                lblTongDoanhThu.Text = tongDT.ToString("N0") + " VNĐ";
                lblSoDon.Text = listHD.Count.ToString("N0");

                // Doanh số nhân viên
                var nvStats = allHD
                    .GroupBy(h => h.IdNhanVien)
                    .Select(g => new { IdNV = g.Key, SoDon = g.Count(), DoanhThu = g.Sum(h => h.TongTien) })
                    .ToList();

                var resultNV = new List<dynamic>();
                foreach (var item in nvStats)
                {
                    string tenNV = "Hệ thống";
                    if (item.IdNV.HasValue && item.IdNV.Value > 0)
                    {
                        var tk = db.TaiKhoan.FirstOrDefault(t => t.Id == item.IdNV.Value);
                        if (tk != null) tenNV = tk.HoTen;
                    }
                    resultNV.Add(new { Nhân_Viên = tenNV, Số_Đơn = item.SoDon, Doanh_Thu = item.DoanhThu });
                }
                dgvNhanVien.DataSource = resultNV.OrderByDescending(x => x.Doanh_Thu).ToList();

                // Top 5 món bán chạy
                dgvTopMon.DataSource = db.ChiTietHoaDon
                    .Include(ct => ct.IdHoaDonNavigation)
                    .Include(ct => ct.IdDoUongNavigation)
                    .Where(ct => ct.IdHoaDonNavigation.TrangThai == "Đã thanh toán" && ct.IdHoaDonNavigation.NgayThanhToan >= start && ct.IdHoaDonNavigation.NgayThanhToan <= end)
                    .GroupBy(ct => ct.IdDoUongNavigation.TenDoUong)
                    .Select(g => new { Tên_Món = g.Key, Số_Lượng = g.Sum(ct => ct.SoLuong) })
                    .OrderByDescending(x => x.Số_Lượng).Take(5).ToList();

                // Lịch sử giao dịch - LẤY TÊN KHÁCH HÀNG TỪ BẢNG KhachHang
                var lichSu = new List<dynamic>();
                foreach (var h in listHD.OrderByDescending(x => x.NgayThanhToan))
                {
                    // Lấy tên khách hàng từ bảng KhachHang
                    string tenKhach = "Khách vãng lai";
                    if (h.IdKhachHang.HasValue && h.IdKhachHang.Value > 0)
                    {
                        var kh = db.KhachHang.FirstOrDefault(k => k.Id == h.IdKhachHang.Value);
                        if (kh != null) tenKhach = kh.HoTen;
                    }

                    // Lấy tên nhân viên từ bảng TaiKhoan
                    string tenNV = "Hệ thống";
                    if (h.IdNhanVien.HasValue && h.IdNhanVien.Value > 0)
                    {
                        var tk = db.TaiKhoan.FirstOrDefault(t => t.Id == h.IdNhanVien.Value);
                        if (tk != null) tenNV = tk.HoTen;
                    }

                    lichSu.Add(new
                    {
                        Mã_HD = h.Id,
                        Thời_Gian = h.NgayThanhToan,
                        Khách_Hàng = tenKhach,
                        Nhân_Viên = tenNV,
                        Tổng_Tiền = h.TongTien
                    });
                }
                dgvLichSu.DataSource = lichSu;

                if (dgvLichSu.Columns["Tổng_Tiền"] != null)
                    dgvLichSu.Columns["Tổng_Tiền"].DefaultCellStyle.Format = "N0";

                UpdateChart(listHD);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void UpdateChart(List<HoaDon> listHD)
        {
            var dataChart = listHD
                .Where(h => h.NgayThanhToan.HasValue)
                .GroupBy(h => h.NgayThanhToan.Value.Date)
                .Select(g => new { Ngay = g.Key, Tien = g.Sum(h => h.TongTien) ?? 0 })
                .OrderBy(x => x.Ngay).ToList();

            trendChart.Series.Clear();

            // Series chính dạng đường
            Series series = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(41, 128, 185),
                BorderWidth = 3,
                MarkerSize = 6,
                MarkerStyle = MarkerStyle.Circle
            };

            // Series vùng đổ bóng bên dưới
            Series areaSeries = new Series("Xu hướng")
            {
                ChartType = SeriesChartType.Area,
                Color = Color.FromArgb(100, 41, 128, 185),
                BorderWidth = 0
            };

            foreach (var item in dataChart)
            {
                series.Points.AddXY(item.Ngay.ToString("dd/MM"), item.Tien);
                areaSeries.Points.AddXY(item.Ngay.ToString("dd/MM"), item.Tien);
            }

            trendChart.Series.Add(areaSeries);
            trendChart.Series.Add(series);

            trendChart.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
            trendChart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

            // Đặt series vùng ở dưới cùng
            trendChart.Series["Xu hướng"].ChartArea = trendChart.ChartAreas[0].Name;
        }

        private void DgvLichSu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int maHD = (int)dgvLichSu.Rows[e.RowIndex].Cells["Mã_HD"].Value;

            var chiTiet = db.ChiTietHoaDon
                .Include(ct => ct.IdDoUongNavigation)
                .Where(ct => ct.IdHoaDon == maHD)
                .Select(ct => new
                {
                    Tên = ct.IdDoUongNavigation.TenDoUong,
                    SL = ct.SoLuong ?? 0,
                    Giá = ct.IdDoUongNavigation.GiaBan ?? 0,
                    Thành_Tiền = (ct.SoLuong ?? 0) * (ct.IdDoUongNavigation.GiaBan ?? 0)
                }).ToList();

            string info = $"--- CHI TIẾT HÓA ĐƠN #{maHD} ---\n\n";
            foreach (var x in chiTiet)
                info += $"{x.Tên,-20} x{x.SL} = {x.Thành_Tiền:N0}\n";

            MessageBox.Show(info, "Chi tiết đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportToExcel(DataGridView dgv)
        {
            if (dgv.Rows.Count == 0) return;
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xls", FileName = $"BaoCao_{DateTime.Now:yyyyMMdd}.xls" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.Unicode))
                    {
                        for (int i = 0; i < dgv.Columns.Count; i++) sw.Write(dgv.Columns[i].HeaderText + "\t");
                        sw.WriteLine();
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            for (int j = 0; j < dgv.Columns.Count; j++) sw.Write(row.Cells[j].Value + "\t");
                            sw.WriteLine();
                        }
                    }
                    MessageBox.Show("Xuất file thành công!", "Thông báo");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
    }
}