using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using BLL;
using DAL.Models;
using System.IO;

namespace GUI
{
    public class frmDoUong : Form
    {
        DoUongBLL drinkBLL = new DoUongBLL();
        LoaiDoUongBLL catBLL = new LoaiDoUongBLL();

        DataGridView dgv;
        TextBox txtId, txtTen, txtGia, txtAnh, txtSearch;
        ComboBox cbLoai;
        PictureBox picFood;
        Button btnAdd, btnEdit, btnDelete, btnReset;
        bool isPlaceholder = true;

        // Đường dẫn thư mục lưu ảnh
        private string imageFolderPath;

        public frmDoUong()
        {
            // Lấy đường dẫn thư mục images trong project
            imageFolderPath = Path.Combine(Application.StartupPath, "images");
            if (!Directory.Exists(imageFolderPath))
            {
                Directory.CreateDirectory(imageFolderPath);
            }

            InitializeModernUI();
            LoadCategories();
            LoadData();
        }

        private void InitializeModernUI()
        {
            this.Text = "Hệ thống quản lý - Quản lý đồ uống";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label lblHeader = new Label
            {
                Text = "QUẢN LÝ ĐỒ UỐNG",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel pnlInput = new Panel { Dock = DockStyle.Left, Width = 400, Padding = new Padding(20), AutoScroll = true };

            txtId = new TextBox { Width = 340, ReadOnly = true, BackColor = Color.FromArgb(240, 240, 240), Font = new Font("Arial", 11) };
            txtTen = new TextBox { Width = 340, Font = new Font("Arial", 11) };
            cbLoai = new ComboBox { Width = 340, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 11) };
            txtGia = new TextBox { Width = 340, Font = new Font("Arial", 11) };
            txtAnh = new TextBox { Width = 260, Font = new Font("Arial", 10), ReadOnly = true };

            AddInput(pnlInput, "Mã món ăn (Hệ thống):", txtId, 10);
            AddInput(pnlInput, "Tên đồ uống/món ăn:", txtTen, 75);
            AddInput(pnlInput, "Loại danh mục:", cbLoai, 140);
            AddInput(pnlInput, "Giá bán (VNĐ):", txtGia, 200);
            AddInput(pnlInput, "Tên file ảnh:", txtAnh, 260);

            Button btnBrowse = new Button { Text = "Chọn ảnh", Location = new Point(325, 285), Size = new Size(55, 28), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat };
            btnBrowse.Click += BtnBrowse_Click;
            pnlInput.Controls.Add(btnBrowse);

            Label lblImage = new Label { Text = "Xem trước hình ảnh:", Location = new Point(20, 325), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            picFood = new PictureBox { Location = new Point(20, 350), Size = new Size(340, 180), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(248, 249, 250) };
            pnlInput.Controls.Add(lblImage); pnlInput.Controls.Add(picFood);

            btnAdd = new Button { Text = "Thêm mới", Location = new Point(20, 550), Width = 160, Height = 45, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnEdit = new Button { Text = "Cập nhật", Location = new Point(200, 550), Width = 160, Height = 45, BackColor = Color.FromArgb(255, 193, 7), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnDelete = new Button { Text = "Xóa món ăn", Location = new Point(20, 610), Width = 340, Height = 45, BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnReset = new Button { Text = "Làm mới dữ liệu", Location = new Point(20, 670), Width = 340, Height = 45, BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 10, FontStyle.Bold), Cursor = Cursors.Hand };

            pnlInput.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnReset });

            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 20, 20) };
            txtSearch = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 12, FontStyle.Italic), ForeColor = Color.Gray, Text = "🔍 Nhập tên món ăn cần tìm...", Height = 35 };

            txtSearch.Enter += (s, e) => { if (isPlaceholder) { isPlaceholder = false; txtSearch.Text = ""; txtSearch.ForeColor = Color.Black; txtSearch.Font = new Font("Segoe UI", 12, FontStyle.Regular); } };
            txtSearch.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { isPlaceholder = true; txtSearch.Text = "🔍 Nhập tên món ăn cần tìm..."; txtSearch.ForeColor = Color.Gray; txtSearch.Font = new Font("Segoe UI", 12, FontStyle.Italic); } };
            txtSearch.TextChanged += (s, e) => { if (!isPlaceholder) LoadData(txtSearch.Text.Trim()); };

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 40 },
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };
            dgv.CellClick += Dgv_CellClick;

            pnlRight.Controls.Add(dgv);
            pnlRight.Controls.Add(new Label { Dock = DockStyle.Top, Height = 15 });
            pnlRight.Controls.Add(txtSearch);

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlInput);
            this.Controls.Add(lblHeader);

            btnAdd.Click += (s, e) => {
                try
                {
                    if (drinkBLL.ThemDoUong(txtTen.Text, double.Parse(txtGia.Text), (int)cbLoai.SelectedValue, txtAnh.Text))
                    { MessageBox.Show("Thêm thành công!"); LoadData(); ClearInput(); }
                }
                catch { MessageBox.Show("Vui lòng nhập đúng định dạng giá!"); }
            };

            btnEdit.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtId.Text)) return;
                if (drinkBLL.SuaDoUong(int.Parse(txtId.Text), txtTen.Text, double.Parse(txtGia.Text), (int)cbLoai.SelectedValue, txtAnh.Text))
                { MessageBox.Show("Cập nhật thành công!"); LoadData(); }
            };

            btnDelete.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtId.Text)) return;
                if (MessageBox.Show("Xóa món này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    // Xóa cả file ảnh nếu có
                    string oldImagePath = Path.Combine(imageFolderPath, txtAnh.Text);
                    if (File.Exists(oldImagePath))
                    {
                        File.Delete(oldImagePath);
                    }
                    if (drinkBLL.XoaDoUong(int.Parse(txtId.Text))) { LoadData(); ClearInput(); }
                }
            };

            btnReset.Click += (s, e) => { ClearInput(); LoadData(); };
        }

        private void AddInput(Panel p, string label, Control c, int yPos)
        {
            p.Controls.Add(new Label { Text = label, Location = new Point(20, yPos), AutoSize = true, Font = new Font("Arial", 10) });
            c.Location = new Point(20, yPos + 25); p.Controls.Add(c);
        }

        // ==================== SỬA LẠI PHẦN NÀY ====================
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.gif" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Lấy tên file (không lấy đường dẫn)
                string fileName = Path.GetFileName(ofd.FileName);

                // Đường dẫn đích trong thư mục images
                string destPath = Path.Combine(imageFolderPath, fileName);

                // Copy file ảnh vào thư mục images (nếu chưa có)
                if (!File.Exists(destPath))
                {
                    File.Copy(ofd.FileName, destPath);
                }

                // Lưu TÊN FILE vào textbox (không phải đường dẫn đầy đủ)
                txtAnh.Text = fileName;

                // Hiển thị ảnh xem trước từ file đã copy
                LoadImageSafe(destPath);
            }
        }

        private void LoadImageSafe(string path)
        {
            try
            {
                if (picFood.Image != null) picFood.Image.Dispose();

                // Nếu path là tên file (không có đường dẫn), thêm đường dẫn đầy đủ
                string fullPath = path;
                if (!File.Exists(fullPath) && !Path.IsPathRooted(path))
                {
                    fullPath = Path.Combine(imageFolderPath, path);
                }

                if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
                {
                    byte[] bytes = File.ReadAllBytes(fullPath);
                    using (MemoryStream ms = new MemoryStream(bytes)) { picFood.Image = Image.FromStream(ms); }
                }
                else picFood.Image = null;
            }
            catch { picFood.Image = null; }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string tenMonChon = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
                var listFull = drinkBLL.LayDanhSachDoUong();
                var drink = listFull.FirstOrDefault(x => x.TenDoUong == tenMonChon);

                if (drink != null)
                {
                    txtId.Text = drink.Id.ToString();
                    txtTen.Text = drink.TenDoUong;
                    txtGia.Text = drink.GiaBan.ToString();
                    cbLoai.SelectedValue = drink.IdLoai;
                    txtAnh.Text = drink.HinhAnh;

                    // Hiển thị ảnh từ thư mục images
                    if (!string.IsNullOrEmpty(drink.HinhAnh))
                    {
                        string imagePath = Path.Combine(imageFolderPath, drink.HinhAnh);
                        LoadImageSafe(imagePath);
                    }
                    else
                    {
                        picFood.Image = null;
                    }
                }
            }
        }

        void LoadCategories()
        {
            cbLoai.DataSource = catBLL.LayDanhSachLoai();
            cbLoai.DisplayMember = "TenLoai";
            cbLoai.ValueMember = "Id";
        }

        void LoadData(string keyword = "")
        {
            try
            {
                var listDrink = drinkBLL.LayDanhSachDoUong();
                var listCat = catBLL.LayDanhSachLoai();

                var displayList = (from d in listDrink
                                   join c in listCat on d.IdLoai equals c.Id
                                   where string.IsNullOrEmpty(keyword) || d.TenDoUong.ToLower().Contains(keyword.ToLower())
                                   select new
                                   {
                                       TenMon = d.TenDoUong,
                                       GiaBan = d.GiaBan,
                                       Loai = c.TenLoai
                                   }).ToList();

                dgv.DataSource = null;
                dgv.DataSource = displayList;

                if (dgv.Columns.Count > 0)
                {
                    dgv.Columns[0].HeaderText = "Tên món";
                    dgv.Columns[1].HeaderText = "Giá bán";
                    dgv.Columns[1].DefaultCellStyle.Format = "N0";
                    dgv.Columns[2].HeaderText = "Loại đồ uống";
                }
            }
            catch { }
        }

        void ClearInput()
        {
            txtId.Clear(); txtTen.Clear(); txtGia.Clear(); txtAnh.Clear();
            if (picFood.Image != null) picFood.Image.Dispose();
            picFood.Image = null;
            txtTen.Focus();
        }
    }
}