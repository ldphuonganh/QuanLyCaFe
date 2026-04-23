using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BLL;
using DAL.Models;

namespace GUI
{
    public partial class frmTableLayout : Form
    {
        private BanBLL banBLL = new BanBLL();
        private FlowLayoutPanel flpMain;

        public frmTableLayout()
        {
            InitializeComponentLayout();
            this.Load += (s, e) => LoadTableGrouped();
        }

        private void InitializeComponentLayout()
        {
            // ✅ FIX FULLSCREEN CHUẨN
            this.FormBorderStyle = FormBorderStyle.None;
            this.AutoSize = false;
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(245, 246, 250);

            Label lblHeader = new Label
            {
                Text = "☕ DANH SÁCH BÀN THEO KHU VỰC",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(44, 62, 80),
                BackColor = Color.White
            };

            flpMain = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(40),
                BackColor = Color.Transparent
            };

            this.Controls.Add(flpMain);
            this.Controls.Add(lblHeader);

            // ✅ FIX: luôn bám theo form cha
            this.Resize += (s, e) =>
            {
                if (this.Parent != null)
                {
                    this.Size = this.Parent.ClientSize;
                }
            };
        }

        public void LoadTableGrouped()
        {
            flpMain.Visible = false;
            flpMain.Controls.Clear();

            List<Ban> fullList = banBLL.LayDanhSachBan();

            if (fullList == null || fullList.Count == 0)
            {
                flpMain.Visible = true;
                return;
            }

            var activeTables = fullList.Where(p => p.TrangThai != null &&
                                                 !p.TrangThai.Trim().Equals("Ẩn", StringComparison.OrdinalIgnoreCase))
                                       .ToList();

            var groups = activeTables.GroupBy(x => x.KhuVuc).OrderBy(x => x.Key).ToList();

            foreach (var g in groups)
            {
                Panel pnlGroupHeader = new Panel
                {
                    Width = flpMain.Width - 100,
                    Height = 50,
                    Margin = new Padding(0, 20, 0, 10)
                };

                Label lblKhu = new Label
                {
                    Text = "📍 " + (string.IsNullOrEmpty(g.Key) ? "KHÁC" : g.Key.ToUpper()),
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 152, 219),
                    AutoSize = true,
                    Location = new Point(0, 10)
                };

                Panel line = new Panel
                {
                    BackColor = Color.LightGray,
                    Height = 2,
                    Width = 800,
                    Location = new Point(0, 40)
                };

                pnlGroupHeader.Controls.AddRange(new Control[] { lblKhu, line });
                flpMain.Controls.Add(pnlGroupHeader);

                FlowLayoutPanel flpSub = new FlowLayoutPanel
                {
                    Width = flpMain.Width - 100,
                    AutoSize = true,
                    Padding = new Padding(0)
                };

                foreach (var item in g)
                {
                    Button btn = new Button
                    {
                        Width = 140,
                        Height = 140,
                        Text = $"{item.TenBan}\n\n{item.TrangThai}",
                        Tag = item,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Margin = new Padding(15),
                        Cursor = Cursors.Hand,
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    btn.FlatAppearance.BorderSize = 0;

                    if (item.TrangThai != null && item.TrangThai.Trim().Equals("Trống", StringComparison.OrdinalIgnoreCase))
                    {
                        btn.BackColor = Color.FromArgb(46, 204, 113);
                        btn.ForeColor = Color.White;
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(231, 76, 60);
                        btn.ForeColor = Color.White;
                    }

                    btn.Click += BtnTable_Click;
                    flpSub.Controls.Add(btn);
                }

                flpMain.Controls.Add(flpSub);
            }

            flpMain.Visible = true;
        }

        private void BtnTable_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Ban ban = btn.Tag as Ban;

            if (ban != null)
            {
                frmOrder fOrder = new frmOrder(ban.Id, ban.TenBan);

                fOrder.OnTableUpdated += () =>
                {
                    LoadTableGrouped();
                };

                fOrder.ShowDialog();
                LoadTableGrouped();
            }
        }
    }
}