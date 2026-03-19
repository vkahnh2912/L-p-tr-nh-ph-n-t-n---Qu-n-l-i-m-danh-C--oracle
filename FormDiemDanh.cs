using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace QuanLyDiemDanh
{
    public class FormDiemDanh : Form
    {
        private Color clrPrimary   = Color.FromArgb(15, 23, 42);
        private Color clrSecondary = Color.FromArgb(30, 41, 59);
        private Color clrAccent    = Color.FromArgb(245, 158, 11);  // Amber for attendance
        private Color clrAccent2   = Color.FromArgb(16, 185, 129);
        private Color clrAccent4   = Color.FromArgb(239, 68, 68);
        private Color clrAccent5   = Color.FromArgb(251, 113, 133);
        private Color clrText      = Color.FromArgb(241, 245, 249);
        private Color clrTextMuted = Color.FromArgb(148, 163, 184);
        private Color clrBorder    = Color.FromArgb(51, 65, 85);
        private Color clrInput     = Color.FromArgb(15, 23, 42);

        private DataGridView dgvDiemDanh, dgvSinhVien;
        private ComboBox cboLop, cboMon, cboTrangThai;
        private DateTimePicker dtpNgay;
        private TextBox txtSearch, txtPhong, txtGhiChu;
        private Label lblStatus;
        private Button btnDiemDanh, btnLuu, btnXoa, btnLoad;

        public FormDiemDanh()
        {
            this.Text = "📅  ĐIỂM DANH SINH VIÊN";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrPrimary;
            this.Font = new Font("Segoe UI", 9F);
            BuildUI();
        }

        private void BuildUI()
        {
            // Header
            var header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = clrSecondary };
            header.Paint += (s, e) => {
                e.Graphics.DrawLine(new Pen(clrAccent, 2), 0, 54, header.Width, 54);
                e.Graphics.FillRectangle(new SolidBrush(clrAccent), 0, 0, 5, 55);
            };
            header.Controls.Add(new Label
            {
                Text = "📅   ĐIỂM DANH SINH VIÊN",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = clrAccent,
                Location = new Point(15, 13),
                Size = new Size(400, 30),
                BackColor = Color.Transparent
            });
            this.Controls.Add(header);

            // Top filter bar
            var filterBar = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = clrPrimary, Padding = new Padding(10, 10, 10, 0) };

            AddLabel(filterBar, "Chọn Lớp:", 10, 8);
            cboLop = new ComboBox { Location = new Point(80, 5), Size = new Size(160, 28), BackColor = clrInput, ForeColor = clrText, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList };
            LoadCombo(cboLop, "SELECT MA_LOP, TEN_LOP FROM LOP", "TEN_LOP", "MA_LOP");
            filterBar.Controls.Add(cboLop);

            AddLabel(filterBar, "Môn Học:", 255, 8);
            cboMon = new ComboBox { Location = new Point(315, 5), Size = new Size(175, 28), BackColor = clrInput, ForeColor = clrText, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList };
            LoadCombo(cboMon, "SELECT MA_MON, TEN_MON FROM MON_HOC", "TEN_MON", "MA_MON");
            filterBar.Controls.Add(cboMon);

            AddLabel(filterBar, "Ngày:", 505, 8);
            dtpNgay = new DateTimePicker { Location = new Point(545, 5), Size = new Size(145, 28), Format = DateTimePickerFormat.Short, BackColor = clrInput, CalendarForeColor = clrText };
            filterBar.Controls.Add(dtpNgay);

            AddLabel(filterBar, "Phòng:", 705, 8);
            txtPhong = new TextBox { Location = new Point(750, 5), Size = new Size(80, 28), BackColor = clrInput, ForeColor = clrText, BorderStyle = BorderStyle.FixedSingle, Text = "P101" };
            filterBar.Controls.Add(txtPhong);

            btnLoad = CreateButton("📋 Tải DS", clrAccent, 845, 5, 110, 30);
            btnLoad.Click += (s, e) => LoadSinhVienDiemDanh();
            filterBar.Controls.Add(btnLoad);

            this.Controls.Add(filterBar);

            // Main content
            var split = new SplitContainer { Dock = DockStyle.Fill, BackColor = clrPrimary, SplitterDistance = 580 };
            this.Controls.Add(split);
            split.BringToFront();

            // LEFT: Danh sách SV để điểm danh
            BuildSVCheckPanel(split.Panel1);

            // RIGHT: Lịch sử điểm danh
            BuildHistoryPanel(split.Panel2);
        }

        private void BuildSVCheckPanel(Panel parent)
        {
            parent.BackColor = clrPrimary;

            var lbl = new Label { Text = "📋  DANH SÁCH SINH VIÊN - ĐIỂM DANH", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrText, Location = new Point(10, 10), Size = new Size(400, 22), BackColor = Color.Transparent };
            parent.Controls.Add(lbl);

            // Legend
            var legends = new (string text, Color clr)[] {
                ("✅ Có mặt", clrAccent2), ("❌ Vắng mặt", clrAccent4), ("⏰ Muộn", clrAccent), ("📝 Phép", Color.FromArgb(99, 179, 237))
            };
            int lx = 10;
            foreach (var leg in legends)
            {
                parent.Controls.Add(new Label { Text = leg.text, Font = new Font("Segoe UI", 8.5F), ForeColor = leg.clr, Location = new Point(lx, 36), Size = new Size(90, 18), BackColor = Color.Transparent });
                lx += 95;
            }

            dgvSinhVien = new DataGridView
            {
                Location = new Point(10, 60),
                BackgroundColor = clrSecondary,
                GridColor = clrBorder,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9F),
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvSinhVien.Size = new Size(parent.Width - 20, parent.Height - 120);

            StyleGrid(dgvSinhVien, clrAccent);

            // Add columns manually
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "MA_SV", HeaderText = "Mã SV", Width = 90, ReadOnly = true });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "HO_TEN", HeaderText = "Họ và Tên", Width = 180, ReadOnly = true });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "LOP", HeaderText = "Lớp", Width = 90, ReadOnly = true });

            var cboCol = new DataGridViewComboBoxColumn
            {
                Name = "TRANG_THAI",
                HeaderText = "Trạng Thái",
                Width = 110,
                ReadOnly = false
            };
            cboCol.Items.AddRange("Có mặt", "Vắng mặt", "Muộn", "Phép");
            dgvSinhVien.Columns.Add(cboCol);
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "GHI_CHU", HeaderText = "Ghi Chú", ReadOnly = false });

            parent.Controls.Add(dgvSinhVien);

            // Bottom actions
            lblStatus = new Label { Text = "Chọn lớp và ngày, sau đó nhấn 'Tải DS'", Font = new Font("Segoe UI", 9F), ForeColor = clrTextMuted, Location = new Point(10, parent.Height - 50), Size = new Size(300, 20), BackColor = Color.Transparent, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            parent.Controls.Add(lblStatus);

            btnLuu = CreateButton("💾 LƯU ĐIỂM DANH", clrAccent2, parent.Width - 210, parent.Height - 55, 190, 36);
            btnLuu.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuu.Click += (s, e) => LuuDiemDanh();
            parent.Controls.Add(btnLuu);
        }

        private void BuildHistoryPanel(Panel parent)
        {
            parent.BackColor = clrPrimary;

            var lbl = new Label { Text = "📊  LỊCH SỬ ĐIỂM DANH", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrText, Location = new Point(10, 10), Size = new Size(300, 22), BackColor = Color.Transparent };
            parent.Controls.Add(lbl);

            txtSearch = new TextBox { Location = new Point(10, 38), Size = new Size(200, 28), BackColor = clrInput, ForeColor = clrText, BorderStyle = BorderStyle.FixedSingle, Text = "Tìm kiếm..." };
            txtSearch.GotFocus  += (s, e) => { if (txtSearch.Text == "Tìm kiếm...") { txtSearch.Text = ""; txtSearch.ForeColor = clrText; } };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrEmpty(txtSearch.Text)) { txtSearch.Text = "Tìm kiếm..."; txtSearch.ForeColor = clrTextMuted; } };
            parent.Controls.Add(txtSearch);

            var btnSearch = CreateButton("🔍", clrSecondary, 220, 38, 40, 28);
            btnSearch.Click += (s, e) => LoadHistory();
            parent.Controls.Add(btnSearch);

            var btnRefresh = CreateButton("🔄 Tải lại", clrAccent, 270, 38, 90, 28);
            btnRefresh.Click += (s, e) => LoadHistory();
            parent.Controls.Add(btnRefresh);

            dgvDiemDanh = new DataGridView
            {
                Location = new Point(10, 74),
                BackgroundColor = clrSecondary,
                GridColor = clrBorder,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9F),
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right,
                Size = new Size(parent.Width - 20, parent.Height - 90)
            };
            StyleGrid(dgvDiemDanh, clrAccent);
            parent.Controls.Add(dgvDiemDanh);

            LoadHistory();
        }

        private void LoadSinhVienDiemDanh()
        {
            try
            {
                if (cboLop.SelectedValue == null) { ShowMsg("Vui lòng chọn lớp!", false); return; }

                string sql = @"SELECT sv.MA_SV, sv.HO_TEN, l.TEN_LOP LOP
                    FROM SINH_VIEN sv
                    JOIN LOP l ON sv.MA_LOP = l.MA_LOP
                    WHERE sv.MA_LOP = :lop AND sv.TRANG_THAI = 1
                    ORDER BY sv.MA_SV";

                var dt = DatabaseHelper.ExecuteQuery(sql, new[] { new OracleParameter("lop", cboLop.SelectedValue.ToString()) });

                dgvSinhVien.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    int idx = dgvSinhVien.Rows.Add();
                    dgvSinhVien.Rows[idx].Cells["MA_SV"].Value = row["MA_SV"].ToString();
                    dgvSinhVien.Rows[idx].Cells["HO_TEN"].Value = row["HO_TEN"].ToString();
                    dgvSinhVien.Rows[idx].Cells["LOP"].Value = row["LOP"].ToString();
                    dgvSinhVien.Rows[idx].Cells["TRANG_THAI"].Value = "Có mặt";
                    dgvSinhVien.Rows[idx].Cells["GHI_CHU"].Value = "";
                }

                ShowMsg($"✅  Đã tải {dt.Rows.Count} sinh viên", true);
            }
            catch (Exception ex) { ShowMsg("❌  " + ex.Message, false); }
        }

        private void LuuDiemDanh()
        {
            if (dgvSinhVien.Rows.Count == 0) { ShowMsg("Không có dữ liệu để lưu!", false); return; }

            try
            {
                int count = 0;
                foreach (DataGridViewRow row in dgvSinhVien.Rows)
                {
                    if (row.IsNewRow) continue;
                    string maSV = row.Cells["MA_SV"].Value?.ToString() ?? "";
                    string tt   = row.Cells["TRANG_THAI"].Value?.ToString() ?? "Có mặt";
                    string ghiChu = row.Cells["GHI_CHU"].Value?.ToString() ?? "";

                    string sql = @"INSERT INTO DIEM_DANH (MA_DD, MA_LICH, MA_SV, TRANG_THAI, GHI_CHU, THOI_GIAN_DD, NGAY_TAO)
                        VALUES (SEQ_DIEM_DANH.NEXTVAL, 1, :sv, :tt, :gc, SYSDATE, SYSDATE)";

                    DatabaseHelper.ExecuteNonQuery(sql, new[]
                    {
                        new OracleParameter("sv", maSV),
                        new OracleParameter("tt", tt),
                        new OracleParameter("gc", ghiChu)
                    });
                    count++;
                }

                ShowMsg($"✅  Đã lưu điểm danh cho {count} sinh viên!", true);
                LoadHistory();
            }
            catch (Exception ex) { ShowMsg("❌  " + ex.Message, false); }
        }

        private void LoadHistory()
        {
            try
            {
                string sql = @"SELECT dd.MA_DD, sv.MA_SV, sv.HO_TEN,
                    l.TEN_LOP, dd.TRANG_THAI,
                    TO_CHAR(dd.THOI_GIAN_DD,'DD/MM/YYYY HH24:MI') THOI_GIAN,
                    dd.GHI_CHU
                FROM DIEM_DANH dd
                JOIN SINH_VIEN sv ON dd.MA_SV = sv.MA_SV
                LEFT JOIN LOP l ON sv.MA_LOP = l.MA_LOP
                ORDER BY dd.MA_DD DESC";

                var dt = DatabaseHelper.ExecuteQuery(sql);
                dgvDiemDanh.DataSource = dt;

                if (dgvDiemDanh.Columns.Count > 0)
                {
                    SetHeader(dgvDiemDanh, "MA_DD", "Mã DD");
                    SetHeader(dgvDiemDanh, "MA_SV", "Mã SV");
                    SetHeader(dgvDiemDanh, "HO_TEN", "Họ Tên");
                    SetHeader(dgvDiemDanh, "TEN_LOP", "Lớp");
                    SetHeader(dgvDiemDanh, "TRANG_THAI", "Trạng Thái");
                    SetHeader(dgvDiemDanh, "THOI_GIAN", "Thời Gian");
                    SetHeader(dgvDiemDanh, "GHI_CHU", "Ghi Chú");
                }

                // Color rows by status
                foreach (DataGridViewRow row in dgvDiemDanh.Rows)
                {
                    string tt = row.Cells["TRANG_THAI"]?.Value?.ToString() ?? "";
                    if (tt == "Vắng mặt") row.DefaultCellStyle.ForeColor = clrAccent4;
                    else if (tt == "Có mặt") row.DefaultCellStyle.ForeColor = clrAccent2;
                    else if (tt == "Muộn") row.DefaultCellStyle.ForeColor = clrAccent;
                }
            }
            catch { }
        }

        private void StyleGrid(DataGridView dgv, Color accent)
        {
            dgv.DefaultCellStyle.BackColor = clrSecondary;
            dgv.DefaultCellStyle.ForeColor = clrText;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, accent.R, accent.G, accent.B);
            dgv.DefaultCellStyle.SelectionForeColor = accent;
            dgv.DefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = accent;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 34;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 50);
        }

        private void LoadCombo(ComboBox cbo, string sql, string disp, string val)
        {
            try
            {
                var dt = DatabaseHelper.ExecuteQuery(sql);
                cbo.DataSource = dt;
                cbo.DisplayMember = disp;
                cbo.ValueMember = val;
            }
            catch { }
        }

        private void SetHeader(DataGridView dgv, string col, string header)
        {
            if (dgv.Columns.Contains(col)) dgv.Columns[col].HeaderText = header;
        }

        private void AddLabel(Panel p, string text, int x, int y)
        {
            p.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 9F), ForeColor = clrTextMuted, Location = new Point(x, y + 7), Size = new Size(70, 18), BackColor = Color.Transparent });
        }

        private Button CreateButton(string text, Color color, int x, int y, int w, int h)
        {
            var btn = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, h), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ShowMsg(string msg, bool ok)
        {
            if (lblStatus != null) { lblStatus.Text = msg; lblStatus.ForeColor = ok ? clrAccent2 : clrAccent4; }
        }
    }
}
