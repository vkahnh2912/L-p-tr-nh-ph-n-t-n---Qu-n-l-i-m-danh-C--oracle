using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyDiemDanh
{
    public partial class FormMenu : Form
    {
        private System.Windows.Forms.Timer clockTimer;
        private Label lblClock, lblCoSoBadge, lblCoSoSidebar;
        private Panel sidePanel, mainPanel, headerPanel, avatarCircle;
        private Button btnCS1Active, btnCS2Active;

        private Color clrPrimary = Color.FromArgb(10, 18, 35);
        private Color clrSecondary = Color.FromArgb(22, 33, 55);
        private Color clrCard = Color.FromArgb(28, 42, 68);
        private Color clrAccent = Color.FromArgb(56, 189, 248);
        private Color clrAccent2 = Color.FromArgb(16, 185, 129);
        private Color clrAccent3 = Color.FromArgb(245, 158, 11);
        private Color clrAccent4 = Color.FromArgb(239, 68, 68);
        private Color clrAccent5 = Color.FromArgb(168, 85, 247);
        private Color clrCS1 = Color.FromArgb(34, 197, 94);
        private Color clrCS2 = Color.FromArgb(251, 146, 60);
        private Color clrText = Color.FromArgb(241, 245, 249);
        private Color clrMuted = Color.FromArgb(100, 116, 139);
        private Color clrBorder = Color.FromArgb(40, 58, 90);

        public FormMenu()
        {
            InitializeComponent();
            this.Text = "HỆ THỐNG QUẢN LÝ ĐIỂM DANH - VŨ TRỌNG KHÁNH";
            this.Size = new Size(1400, 860);
            this.MinimumSize = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrPrimary;
            this.Font = new Font("Segoe UI", 9F);
            this.WindowState = FormWindowState.Maximized;

            try { DatabaseHelper.CreateTablesIfNotExists(); }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️  Không thể kết nối Oracle.\n\n" + ex.Message,
                    "Thông Báo Kết Nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            BuildHeader();
            BuildSidebar();
            BuildMain();
            StartClock();
        }

        // ═══════════════════════════════════════════════
        //  HEADER
        // ═══════════════════════════════════════════════
        private void BuildHeader()
        {
            headerPanel = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = clrSecondary };
            headerPanel.Paint += (s, e) => {
                // gradient bottom border
                var rect = new Rectangle(0, 68, headerPanel.Width, 2);
                using (var br = new LinearGradientBrush(rect, Color.Transparent, CurrentAccent(), 0F))
                    e.Graphics.FillRectangle(br, rect);
                // side accent bar
                e.Graphics.FillRectangle(new SolidBrush(CurrentAccent()), 0, 0, 4, 70);
            };

            // Logo circle
            var logoCircle = new Panel { Size = new Size(46, 46), Location = new Point(14, 12), BackColor = Color.Transparent };
            logoCircle.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(CurrentAccent()))
                    e.Graphics.FillEllipse(br, 0, 0, 45, 45);
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var font = new Font("Segoe UI", 18F, FontStyle.Bold))
                    e.Graphics.DrawString("📊", font, Brushes.White, new RectangleF(0, 0, 45, 45), sf);
            };
            headerPanel.Controls.Add(logoCircle);

            // Title
            headerPanel.Controls.Add(new Label
            {
                Text = "HỆ THỐNG QUẢN LÝ ĐIỂM DANH",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = clrText,
                Location = new Point(70, 10),
                Size = new Size(560, 30),
                BackColor = Color.Transparent
            });
            headerPanel.Controls.Add(new Label
            {
                Text = "Xây dựng bởi Vũ Trọng Khánh  •  Trường ĐH Kinh Doanh & Công Nghệ Hà Nội",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = clrMuted,
                Location = new Point(70, 40),
                Size = new Size(560, 18),
                BackColor = Color.Transparent
            });

            // ── Co So Switcher ──
            var csGroup = new Panel { Size = new Size(290, 46), BackColor = Color.FromArgb(15, 25, 45) };
            csGroup.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(clrBorder, 1))
                    e.Graphics.DrawRectangle(p, 0, 0, csGroup.Width - 1, csGroup.Height - 1);
            };
            csGroup.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnCS1Active = MakeCSButton("🏙  Hà Nội", clrCS1, 4, 4, 137, 38, 1);
            btnCS2Active = MakeCSButton("🏘  Từ Sơn", clrCS2, 148, 4, 137, 38, 2);
            csGroup.Controls.Add(btnCS1Active);
            csGroup.Controls.Add(btnCS2Active);
            headerPanel.Controls.Add(csGroup);

            // Badge đang dùng
            lblCoSoBadge = new Label
            {
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = clrCS1,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(200, 16)
            };
            lblCoSoBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            headerPanel.Controls.Add(lblCoSoBadge);

            // Clock
            lblClock = new Label
            {
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = CurrentAccent(),
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(210, 28),
                BackColor = Color.Transparent
            };
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            headerPanel.Controls.Add(lblClock);

            headerPanel.Resize += (s, e) => {
                csGroup.Location = new Point(headerPanel.Width - 300, 12);
                lblCoSoBadge.Location = new Point(headerPanel.Width - 215, 54);
                lblClock.Location = new Point(headerPanel.Width - 218, 22);
            };

            RefreshCSButtons();
            this.Controls.Add(headerPanel);
        }

        private Button MakeCSButton(string text, Color clr, int x, int y, int w, int h, int csNum)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Tag = csNum
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => SwitchCoSo(csNum);
            return btn;
        }

        private void RefreshCSButtons()
        {
            int cs = DatabaseHelper.CurrentCoSo;
            // CS1
            btnCS1Active.BackColor = cs == 1 ? clrCS1 : Color.FromArgb(30, 42, 65);
            btnCS1Active.ForeColor = cs == 1 ? Color.White : clrMuted;
            // CS2
            btnCS2Active.BackColor = cs == 2 ? clrCS2 : Color.FromArgb(30, 42, 65);
            btnCS2Active.ForeColor = cs == 2 ? Color.White : clrMuted;

            lblCoSoBadge.Text = cs == 1 ? "● Đang dùng: Cơ Sở Hà Nội" : "● Đang dùng: Cơ Sở Từ Sơn";
            lblCoSoBadge.ForeColor = cs == 1 ? clrCS1 : clrCS2;
            if (lblClock != null) lblClock.ForeColor = CurrentAccent();
            headerPanel?.Invalidate();
            sidePanel?.Invalidate();
            lblCoSoSidebar?.Parent?.Invalidate();
            if (lblCoSoSidebar != null)
            {
                lblCoSoSidebar.Text = cs == 1 ? "🏙  Hà Nội – Cơ Sở 1" : "🏘  Từ Sơn – Cơ Sở 2";
                lblCoSoSidebar.ForeColor = CurrentAccent();
                lblCoSoSidebar.Parent?.Invalidate();
            }
            if (avatarCircle != null) avatarCircle.Invalidate();
        }

        private void SwitchCoSo(int cs)
        {
            if (DatabaseHelper.CurrentCoSo == cs) return;
            string name = cs == 1 ? "🏙 Hà Nội – Cơ Sở 1" : "🏘 Từ Sơn – Cơ Sở 2";
            if (MessageBox.Show($"Chuyển sang  {name} ?\nDữ liệu sẽ tải lại từ database cơ sở {cs}.",
                    "Chuyển Cơ Sở", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1) != DialogResult.Yes) return;

            int prev = DatabaseHelper.CurrentCoSo;
            DatabaseHelper.CurrentCoSo = cs;
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show($"❌  Không thể kết nối {name}!\nKiểm tra lại chuỗi kết nối trong DatabaseHelper.cs",
                    "Lỗi Kết Nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DatabaseHelper.CurrentCoSo = prev;
                return;
            }
            try { DatabaseHelper.CreateTablesIfNotExists(); } catch { }
            RefreshCSButtons();
            ShowDashboard();
            MessageBox.Show($"✅  Đã chuyển sang  {name}  thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private Color CurrentAccent() => DatabaseHelper.CurrentCoSo == 1 ? clrCS1 : clrCS2;

        // ═══════════════════════════════════════════════
        //  SIDEBAR
        // ═══════════════════════════════════════════════
        private void BuildSidebar()
        {
            sidePanel = new Panel { Dock = DockStyle.Left, Width = 265, BackColor = clrSecondary };
            sidePanel.Paint += (s, e) => {
                e.Graphics.DrawLine(new Pen(clrBorder, 1), 264, 0, 264, sidePanel.Height);
                // top gradient strip
                var rect = new Rectangle(0, 0, 265, 4);
                using (var br = new LinearGradientBrush(rect, CurrentAccent(), Color.Transparent, 90F))
                    e.Graphics.FillRectangle(br, rect);
            };
            this.Controls.Add(sidePanel);

            int y = 18;

            // ── Avatar ──
            avatarCircle = new Panel { Size = new Size(70, 70), Location = new Point(97, y), BackColor = Color.Transparent };
            avatarCircle.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // glow ring
                using (var p = new Pen(Color.FromArgb(80, CurrentAccent().R, CurrentAccent().G, CurrentAccent().B), 3))
                    e.Graphics.DrawEllipse(p, 1, 1, 67, 67);
                using (var br = new SolidBrush(CurrentAccent()))
                    e.Graphics.FillEllipse(br, 5, 5, 60, 60);
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var font = new Font("Segoe UI", 20F, FontStyle.Bold))
                    e.Graphics.DrawString("VK", font, Brushes.White, new RectangleF(5, 5, 60, 60), sf);
            };
            sidePanel.Controls.Add(avatarCircle);
            y += 76;

            sidePanel.Controls.Add(new Label
            {
                Text = "Vũ Trọng Khánh",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrText,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, y),
                Size = new Size(265, 20),
                BackColor = Color.Transparent
            });
            y += 22;
            sidePanel.Controls.Add(new Label
            {
                Text = "Quản trị viên hệ thống",
                Font = new Font("Segoe UI", 8F),
                ForeColor = clrMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, y),
                Size = new Size(265, 16),
                BackColor = Color.Transparent
            });
            y += 22;

            // ── Co so badge sidebar ──
            var csBadge = new Panel { Size = new Size(225, 30), Location = new Point(20, y), BackColor = Color.Transparent };
            csBadge.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var accent = CurrentAccent();
                using (var br = new SolidBrush(Color.FromArgb(25, accent.R, accent.G, accent.B)))
                    e.Graphics.FillRectangle(br, 0, 0, csBadge.Width, csBadge.Height);
                using (var p = new Pen(Color.FromArgb(70, accent.R, accent.G, accent.B)))
                    e.Graphics.DrawRectangle(p, 0, 0, csBadge.Width - 1, csBadge.Height - 1);
            };
            lblCoSoSidebar = new Label
            {
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = CurrentAccent(),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            csBadge.Controls.Add(lblCoSoSidebar);
            sidePanel.Controls.Add(csBadge);
            y += 38;

            // divider
            var div = new Panel { Size = new Size(225, 1), Location = new Point(20, y), BackColor = clrBorder };
            sidePanel.Controls.Add(div);
            y += 14;

            // ── Nav Items ──
            var navItems = new (string icon, string label, string tag, Color clr)[] {
                ("🏠", "Trang Chủ",          "home", Color.FromArgb(56,189,248)),
                ("👥", "Quản Lý Sinh Viên",  "sv",   Color.FromArgb(16,185,129)),
                ("📅", "Điểm Danh",           "dd",   Color.FromArgb(245,158,11)),
                ("📚", "Quản Lý Môn Học",    "mh",   Color.FromArgb(168,85,247)),
                ("👨‍🏫", "Quản Lý Giáo Viên",  "gv",   Color.FromArgb(251,113,133)),
                ("🏫", "Quản Lý Lớp / Khoa", "lk",   Color.FromArgb(52,211,153)),
                ("📊", "Báo Cáo & Thống Kê", "bc",   Color.FromArgb(99,179,237)),
            };
            foreach (var nav in navItems)
            {
                sidePanel.Controls.Add(MakeNavItem(nav.icon, nav.label, nav.tag, nav.clr, y));
                y += 48;
            }

            // version
            sidePanel.Controls.Add(new Label
            {
                Text = "v2.0  ©  2025  Vũ Trọng Khánh",
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = clrMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 28,
                BackColor = Color.Transparent
            });

            RefreshCSButtons();
        }

        private Panel MakeNavItem(string icon, string text, string tag, Color accent, int y)
        {
            var panel = new Panel { Size = new Size(265, 42), Location = new Point(0, y), BackColor = Color.Transparent, Cursor = Cursors.Hand };
            var bar = new Panel { Size = new Size(4, 42), Location = new Point(0, 0), BackColor = Color.Transparent };

            // Icon box
            var iconBox = new Panel { Size = new Size(32, 32), Location = new Point(14, 5), BackColor = Color.Transparent };
            iconBox.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(Color.FromArgb(25, accent.R, accent.G, accent.B)))
                    e.Graphics.FillRectangle(br, 0, 0, 32, 32);
            };
            var lIcon = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 13F), ForeColor = clrMuted, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill, BackColor = Color.Transparent };
            iconBox.Controls.Add(lIcon);

            var lText = new Label { Text = text, Font = new Font("Segoe UI", 9.5F), ForeColor = clrMuted, Location = new Point(54, 11), Size = new Size(198, 20), BackColor = Color.Transparent };

            panel.Controls.AddRange(new Control[] { bar, iconBox, lText });

            void OnEnter()
            {
                panel.BackColor = Color.FromArgb(18, accent.R, accent.G, accent.B);
                bar.BackColor = accent;
                lText.ForeColor = clrText;
                lIcon.ForeColor = accent;
                iconBox.Invalidate();
            }
            void OnLeave()
            {
                panel.BackColor = Color.Transparent;
                bar.BackColor = Color.Transparent;
                lText.ForeColor = clrMuted;
                lIcon.ForeColor = clrMuted;
                iconBox.Invalidate();
            }

            panel.MouseEnter += (s, e) => OnEnter(); panel.MouseLeave += (s, e) => OnLeave(); panel.MouseClick += (s, e) => HandleNav(tag);
            foreach (Control c in panel.Controls) { c.MouseEnter += (s, e) => OnEnter(); c.MouseLeave += (s, e) => OnLeave(); c.MouseClick += (s, e) => HandleNav(tag); }
            foreach (Control c in iconBox.Controls) { c.MouseEnter += (s, e) => OnEnter(); c.MouseLeave += (s, e) => OnLeave(); c.MouseClick += (s, e) => HandleNav(tag); }
            return panel;
        }

        private void HandleNav(string tag)
        {
            switch (tag)
            {
                case "home": ShowDashboard(); break;
                case "sv": new FormSinhVien().Show(); break;
                case "dd": new FormDiemDanh().Show(); break;
                case "mh": new FormMonHoc().Show(); break;
                case "gv": new FormGiaoVien().Show(); break;
                case "lk": new FormLopKhoa().Show(); break;
                case "bc": new FormBaoCao().Show(); break;
            }
        }

        // ═══════════════════════════════════════════════
        //  MAIN DASHBOARD
        // ═══════════════════════════════════════════════
        private void BuildMain()
        {
            mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = clrPrimary, Padding = new Padding(22) };
            this.Controls.Add(mainPanel);
            mainPanel.BringToFront();
            ShowDashboard();
        }

        private void ShowDashboard()
        {
            mainPanel.Controls.Clear();
            var accent = CurrentAccent();
            int cs = DatabaseHelper.CurrentCoSo;

            // ── Welcome Banner ──
            var banner = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(mainPanel.Width - 44, 120),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            banner.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0, 0, banner.Width, banner.Height);
                Color c1 = cs == 1 ? Color.FromArgb(6, 95, 70) : Color.FromArgb(120, 60, 0);
                Color c2 = cs == 1 ? Color.FromArgb(3, 50, 40) : Color.FromArgb(60, 20, 0);
                using (var br = new LinearGradientBrush(r, c1, c2, LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(br, r);
                // border glow
                using (var p = new Pen(Color.FromArgb(60, accent.R, accent.G, accent.B), 2))
                    e.Graphics.DrawRectangle(p, 0, 0, banner.Width - 1, banner.Height - 1);
            };

            banner.Controls.Add(new Label
            {
                Text = "👋  Chào mừng, Vũ Trọng Khánh!",
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 16),
                Size = new Size(750, 40),
                BackColor = Color.Transparent
            });
            banner.Controls.Add(new Label
            {
                Text = (cs == 1 ? "🏙  Hà Nội – Cơ Sở 1" : "🏘  Từ Sơn – Cơ Sở 2") +
                       "     •     📅  " + DateTime.Now.ToString("dddd, dd MMMM yyyy",
                       new System.Globalization.CultureInfo("vi-VN")),
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(180, 255, 220),
                Location = new Point(22, 62),
                Size = new Size(900, 22),
                BackColor = Color.Transparent
            });

            // CS badge right of banner
            var badgePanel = new Panel { Size = new Size(170, 44), BackColor = Color.FromArgb(50, 0, 0, 0) };
            badgePanel.Location = new Point(banner.Width - 188, 38);
            badgePanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            badgePanel.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(120, accent.R, accent.G, accent.B), 2))
                    e.Graphics.DrawRectangle(p, 0, 0, badgePanel.Width - 1, badgePanel.Height - 1);
            };
            badgePanel.Controls.Add(new Label
            {
                Text = cs == 1 ? "🏙  HÀ NỘI" : "🏘  TỪ SƠN",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = accent,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            });
            banner.Controls.Add(badgePanel);
            mainPanel.Controls.Add(banner);

            // ── Stats Cards ──
            int cy = 135;
            var stats = new (string icon, string label, string table, Color clr)[] {
                ("👥", "Tổng Sinh Viên",  "SINH_VIEN", accent),
                ("✅", "Lần Điểm Danh",  "DIEM_DANH", clrAccent2),
                ("📚", "Môn Học",         "MON_HOC",   clrAccent5),
                ("🏫", "Lớp Học",         "LOP",       clrAccent3),
            };
            int ncards = stats.Length;
            int cw = (mainPanel.Width - 44 - (ncards - 1) * 14) / ncards;
            int cx2 = 0;
            foreach (var st in stats)
            {
                string val = "—";
                try { val = DatabaseHelper.ExecuteQuery($"SELECT COUNT(*) C FROM {st.table}").Rows[0][0]?.ToString() ?? "0"; } catch { }
                var card = MakeStatCard(st.icon, val, st.label, st.clr);
                card.Location = new Point(cx2, cy);
                card.Width = cw;
                card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                mainPanel.Controls.Add(card);
                cx2 += cw + 14;
            }

            // ── Section title ──
            mainPanel.Controls.Add(new Label
            {
                Text = "⚡  Truy Cập Nhanh",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = clrText,
                Location = new Point(0, cy + 115),
                Size = new Size(350, 28),
                BackColor = Color.Transparent
            });

            // ── Quick Action Buttons ──
            int by2 = cy + 150;
            var actions = new (string icon, string label, Color clr, string tag)[] {
                ("👥", "Quản Lý Sinh Viên",  accent,    "sv"),
                ("📅", "Điểm Danh Ngay",      clrAccent2,"dd"),
                ("📊", "Xem Báo Cáo",         clrAccent3,"bc"),
                ("📚", "Quản Lý Môn Học",     clrAccent5,"mh"),
            };
            int nbtns = actions.Length;
            int bw2 = (mainPanel.Width - 44 - (nbtns - 1) * 14) / nbtns;
            int bx2 = 0;
            foreach (var a in actions)
            {
                var btn = MakeQuickBtn(a.icon, a.label, a.clr, a.tag);
                btn.Location = new Point(bx2, by2);
                btn.Width = bw2;
                mainPanel.Controls.Add(btn);
                bx2 += bw2 + 14;
            }
        }

        private Panel MakeStatCard(string icon, string value, string label, Color clr)
        {
            var card = new Panel { Height = 100, BackColor = clrCard };
            card.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // left accent bar
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, 5, card.Height), clr, Color.FromArgb(60, clr.R, clr.G, clr.B), 90F))
                    e.Graphics.FillRectangle(br, 0, 0, 5, card.Height);
                // border
                using (var p = new Pen(Color.FromArgb(40, clr.R, clr.G, clr.B)))
                    e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
            };

            // Icon circle
            var iconCircle = new Panel { Size = new Size(46, 46), Location = new Point(14, 27), BackColor = Color.Transparent };
            iconCircle.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(Color.FromArgb(35, clr.R, clr.G, clr.B)))
                    e.Graphics.FillEllipse(br, 0, 0, 45, 45);
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var f = new Font("Segoe UI Emoji", 18F))
                    e.Graphics.DrawString(icon, f, new SolidBrush(clr), new RectangleF(0, 0, 45, 45), sf);
            };
            card.Controls.Add(iconCircle);

            card.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 26F, FontStyle.Bold), ForeColor = clr, Location = new Point(70, 18), Size = new Size(180, 40), BackColor = Color.Transparent });
            card.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 9F), ForeColor = clrMuted, Location = new Point(70, 58), Size = new Size(180, 20), BackColor = Color.Transparent });
            return card;
        }

        private Panel MakeQuickBtn(string icon, string label, Color clr, string tag)
        {
            var panel = new Panel { Height = 80, BackColor = Color.FromArgb(20, clr.R, clr.G, clr.B), Cursor = Cursors.Hand };
            panel.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(70, clr.R, clr.G, clr.B), 2))
                    e.Graphics.DrawRectangle(p, 0, 0, panel.Width - 1, panel.Height - 1);
                // bottom accent line
                using (var br = new SolidBrush(Color.FromArgb(100, clr.R, clr.G, clr.B)))
                    e.Graphics.FillRectangle(br, 0, panel.Height - 3, panel.Width, 3);
            };

            var lbl = new Label
            {
                Text = icon + "   " + label,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = clr,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            panel.Controls.Add(lbl);
            panel.MouseClick += (s, e) => HandleNav(tag);
            lbl.MouseClick += (s, e) => HandleNav(tag);
            panel.MouseEnter += (s, e) => { panel.BackColor = Color.FromArgb(45, clr.R, clr.G, clr.B); panel.Invalidate(); };
            panel.MouseLeave += (s, e) => { panel.BackColor = Color.FromArgb(20, clr.R, clr.G, clr.B); panel.Invalidate(); };
            lbl.MouseEnter += (s, e) => { panel.BackColor = Color.FromArgb(45, clr.R, clr.G, clr.B); panel.Invalidate(); };
            lbl.MouseLeave += (s, e) => { panel.BackColor = Color.FromArgb(20, clr.R, clr.G, clr.B); panel.Invalidate(); };
            return panel;
        }

        private void StartClock()
        {
            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) => { if (lblClock != null) lblClock.Text = "🕐  " + DateTime.Now.ToString("HH:mm:ss   dd/MM/yyyy"); };
            clockTimer.Start();
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}