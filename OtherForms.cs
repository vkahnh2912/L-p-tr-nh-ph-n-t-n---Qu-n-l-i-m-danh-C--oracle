// ============================================================
// FormMonHoc.cs - Quản Lý Môn Học
// ============================================================
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace QuanLyDiemDanh
{
    public class FormMonHoc : Form
    {
        private Color clrPrimary = Color.FromArgb(15, 23, 42);
        private Color clrSecondary = Color.FromArgb(30, 41, 59);
        private Color clrAccent = Color.FromArgb(168, 85, 247);
        private Color clrAccent2 = Color.FromArgb(16, 185, 129);
        private Color clrAccent4 = Color.FromArgb(239, 68, 68);
        private Color clrText = Color.FromArgb(241, 245, 249);
        private Color clrTextMuted = Color.FromArgb(148, 163, 184);
        private Color clrBorder = Color.FromArgb(51, 65, 85);
        private Color clrInput = Color.FromArgb(15, 23, 42);

        private DataGridView dgv;
        private TextBox txtMaMon, txtTenMon, txtSoTC, txtMoTa, txtSearch;
        private ComboBox cboKhoa;
        private Label lblStatus;

        public FormMonHoc()
        {
            this.Text = "📚  QUẢN LÝ MÔN HỌC";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrPrimary;
            this.Font = new Font("Segoe UI", 9F);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            // Header
            var header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = clrSecondary };
            header.Paint += (s, e) => {
                e.Graphics.DrawLine(new Pen(clrAccent, 2), 0, 54, header.Width, 54);
                e.Graphics.FillRectangle(new SolidBrush(clrAccent), 0, 0, 5, 55);
            };
            header.Controls.Add(new Label { Text = "📚   QUẢN LÝ MÔN HỌC", Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = clrAccent, Location = new Point(15, 13), Size = new Size(400, 30), BackColor = Color.Transparent });
            this.Controls.Add(header);

            var split = new SplitContainer { Dock = DockStyle.Fill, BackColor = clrPrimary, SplitterDistance = 300 };
            this.Controls.Add(split);
            split.BringToFront();

            // LEFT Form
            var fp = new Panel { Dock = DockStyle.Fill, BackColor = clrSecondary, Padding = new Padding(15) };
            split.Panel1.Controls.Add(fp);
            int y = 15;

            fp.Controls.Add(new Label { Text = "📋  THÔNG TIN MÔN HỌC", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrAccent, Location = new Point(15, y), Size = new Size(260, 22), BackColor = Color.Transparent });
            y += 35;

            txtMaMon = AddField(fp, "Mã Môn Học *", ref y);
            txtTenMon = AddField(fp, "Tên Môn Học *", ref y);
            txtSoTC = AddField(fp, "Số Tín Chỉ", ref y);

            fp.Controls.Add(new Label { Text = "Khoa", Font = new Font("Segoe UI", 8.5F), ForeColor = clrTextMuted, Location = new Point(15, y), Size = new Size(260, 18), BackColor = Color.Transparent });
            cboKhoa = new ComboBox { Location = new Point(15, y + 18), Size = new Size(260, 28), BackColor = clrInput, ForeColor = clrText, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList };
            try { var dt = DatabaseHelper.ExecuteQuery("SELECT MA_KHOA, TEN_KHOA FROM KHOA"); cboKhoa.DataSource = dt; cboKhoa.DisplayMember = "TEN_KHOA"; cboKhoa.ValueMember = "MA_KHOA"; } catch { }
            fp.Controls.Add(cboKhoa);
            y += 52;

            fp.Controls.Add(new Label { Text = "Mô Tả", Font = new Font("Segoe UI", 8.5F), ForeColor = clrTextMuted, Location = new Point(15, y), Size = new Size(260, 18), BackColor = Color.Transparent });
            txtMoTa = new TextBox { Location = new Point(15, y + 18), Size = new Size(260, 70), BackColor = clrInput, ForeColor = clrText, BorderStyle = BorderStyle.FixedSingle, Multiline = true };
            fp.Controls.Add(txtMoTa);
            y += 98;

            lblStatus = new Label { Font = new Font("Segoe UI", 8.5F), ForeColor = clrAccent2, Location = new Point(15, y), Size = new Size(260, 20), BackColor = Color.Transparent };
            fp.Controls.Add(lblStatus);
            y += 28;

            var btnThem = CreateBtn("➕ THÊM", clrAccent2, 15, y, 125, 34);
            var btnSua = CreateBtn("✏️ SỬA", clrAccent, 148, y, 125, 34);
            fp.Controls.Add(btnThem); fp.Controls.Add(btnSua);
            y += 44;
            var btnXoa = CreateBtn("🗑️ XÓA", clrAccent4, 15, y, 258, 34);
            fp.Controls.Add(btnXoa);

            btnThem.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtMaMon.Text)) { lblStatus.Text = "Nhập mã môn!"; lblStatus.ForeColor = clrAccent4; return; }
                try
                {
                    DatabaseHelper.ExecuteNonQuery("INSERT INTO MON_HOC VALUES(:m,:t,:s,:k,:mo,SYSDATE)", new[] { new OracleParameter("m", txtMaMon.Text), new OracleParameter("t", txtTenMon.Text), new OracleParameter("s", txtSoTC.Text), new OracleParameter("k", cboKhoa.SelectedValue?.ToString()), new OracleParameter("mo", txtMoTa.Text) });
                    lblStatus.Text = "✅ Thêm thành công!"; lblStatus.ForeColor = clrAccent2; LoadData();
                }
                catch (Exception ex) { lblStatus.Text = "❌ " + ex.Message; lblStatus.ForeColor = clrAccent4; }
            };
            btnSua.Click += (s, e) => {
                try
                {
                    DatabaseHelper.ExecuteNonQuery("UPDATE MON_HOC SET TEN_MON=:t, SO_TIN_CHI=:s, MA_KHOA=:k, MO_TA=:mo WHERE MA_MON=:m", new[] { new OracleParameter("t", txtTenMon.Text), new OracleParameter("s", txtSoTC.Text), new OracleParameter("k", cboKhoa.SelectedValue?.ToString()), new OracleParameter("mo", txtMoTa.Text), new OracleParameter("m", txtMaMon.Text) });
                    lblStatus.Text = "✅ Cập nhật thành công!"; lblStatus.ForeColor = clrAccent2; LoadData();
                }
                catch (Exception ex) { lblStatus.Text = "❌ " + ex.Message; lblStatus.ForeColor = clrAccent4; }
            };
            btnXoa.Click += (s, e) => {
                if (MessageBox.Show("Xóa môn học này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try { DatabaseHelper.ExecuteNonQuery("DELETE FROM MON_HOC WHERE MA_MON=:m", new[] { new OracleParameter("m", txtMaMon.Text) }); lblStatus.Text = "✅ Xóa xong!"; LoadData(); } catch (Exception ex) { lblStatus.Text = "❌ " + ex.Message; }
                }
            };

            // RIGHT Grid
            var rp = new Panel { Dock = DockStyle.Fill, BackColor = clrPrimary, Padding = new Padding(10) };
            split.Panel2.Controls.Add(rp);

            txtSearch = new TextBox { Location = new Point(10, 10), Size = new Size(250, 28), BackColor = Color.FromArgb(30, 41, 59), ForeColor = clrText, BorderStyle = BorderStyle.FixedSingle, Text = "Tìm môn học..." };
            rp.Controls.Add(txtSearch);
            var btnS = CreateBtn("🔍", Color.FromArgb(56, 189, 248), 268, 10, 40, 28);
            btnS.Click += (s, e) => LoadData(txtSearch.Text);
            rp.Controls.Add(btnS);

            dgv = new DataGridView { Location = new Point(10, 46), BackgroundColor = clrSecondary, GridColor = clrBorder, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Font = new Font("Segoe UI", 9F), RowHeadersVisible = false, EnableHeadersVisualStyles = false };
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            dgv.Size = new Size(rp.Width - 20, rp.Height - 60);
            StyleGrid(dgv);
            dgv.CellClick += (s, e) => {
                if (e.RowIndex < 0) return;
                txtMaMon.Text = dgv.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";
                txtTenMon.Text = dgv.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
                txtSoTC.Text = dgv.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
            };
            rp.Controls.Add(dgv);
        }

        private void LoadData(string search = "")
        {
            try
            {
                string sql = "SELECT MA_MON, TEN_MON, SO_TIN_CHI, MA_KHOA, MO_TA FROM MON_HOC";
                if (!string.IsNullOrWhiteSpace(search)) sql += " WHERE UPPER(TEN_MON) LIKE :s OR UPPER(MA_MON) LIKE :s";
                sql += " ORDER BY MA_MON";
                var p = string.IsNullOrWhiteSpace(search) ? null : new[] { new OracleParameter("s", "%" + search.ToUpper() + "%") };
                var dt = DatabaseHelper.ExecuteQuery(sql, p);
                dgv.DataSource = dt;
                if (dgv.Columns.Contains("MA_MON")) dgv.Columns["MA_MON"].HeaderText = "Mã Môn";
                if (dgv.Columns.Contains("TEN_MON")) dgv.Columns["TEN_MON"].HeaderText = "Tên Môn Học";
                if (dgv.Columns.Contains("SO_TIN_CHI")) dgv.Columns["SO_TIN_CHI"].HeaderText = "Số TC";
                if (dgv.Columns.Contains("MA_KHOA")) dgv.Columns["MA_KHOA"].HeaderText = "Khoa";
                if (dgv.Columns.Contains("MO_TA")) dgv.Columns["MO_TA"].HeaderText = "Mô Tả";
                if (lblStatus != null) { lblStatus.Text = $"Tổng: {dt.Rows.Count} môn học"; lblStatus.ForeColor = clrAccent2; }
            }
            catch (Exception ex) { if (lblStatus != null) lblStatus.Text = "❌ " + ex.Message; }
        }

        private TextBox AddField(Panel p, string lbl, ref int y)
        {
            p.Controls.Add(new Label { Text = lbl, Font = new Font("Segoe UI", 8.5F), ForeColor = clrTextMuted, Location = new Point(15, y), Size = new Size(260, 18), BackColor = Color.Transparent });
            var tb = new TextBox { Location = new Point(15, y + 18), Size = new Size(260, 28), BackColor = clrInput, ForeColor = clrText, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10F) };
            p.Controls.Add(tb); y += 52; return tb;
        }

        private Button CreateBtn(string txt, Color clr, int x, int y, int w, int h)
        {
            var b = new Button { Text = txt, Location = new Point(x, y), Size = new Size(w, h), BackColor = clr, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }

        private void StyleGrid(DataGridView g)
        {
            g.DefaultCellStyle.BackColor = clrSecondary; g.DefaultCellStyle.ForeColor = clrText;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, clrAccent.R, clrAccent.G, clrAccent.B);
            g.DefaultCellStyle.SelectionForeColor = clrAccent; g.DefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85); g.ColumnHeadersDefaultCellStyle.ForeColor = clrAccent;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.ColumnHeadersHeight = 36; g.RowTemplate.Height = 34;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 50);
        }
    }

    // ============================================================
    // FormGiaoVien.cs - Quản Lý Giáo Viên (simple)
    // ============================================================
    public class FormGiaoVien : Form
    {
        private Color clrPrimary = Color.FromArgb(15, 23, 42);
        private Color clrSecondary = Color.FromArgb(30, 41, 59);
        private Color clrAccent = Color.FromArgb(251, 113, 133);
        private Color clrAccent2 = Color.FromArgb(16, 185, 129);
        private Color clrAccent4 = Color.FromArgb(239, 68, 68);
        private Color clrText = Color.FromArgb(241, 245, 249);
        private Color clrTextMuted = Color.FromArgb(148, 163, 184);
        private Color clrBorder = Color.FromArgb(51, 65, 85);
        private Color clrInput = Color.FromArgb(15, 23, 42);
        private DataGridView dgv;
        private TextBox txtMa, txtTen, txtEmail, txtSdt;
        private Label lblStatus;

        public FormGiaoVien()
        {
            this.Text = "👨‍🏫  QUẢN LÝ GIÁO VIÊN";
            this.Size = new Size(1050, 650); this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrPrimary; this.Font = new Font("Segoe UI", 9F);
            BuildUI(); LoadData();
        }

        private void BuildUI()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = clrSecondary };
            header.Paint += (s, e) => { e.Graphics.DrawLine(new Pen(clrAccent, 2), 0, 54, header.Width, 54); e.Graphics.FillRectangle(new SolidBrush(clrAccent), 0, 0, 5, 55); };
            header.Controls.Add(new Label { Text = "👨‍🏫   QUẢN LÝ GIÁO VIÊN", Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = clrAccent, Location = new Point(15, 13), Size = new Size(400, 30), BackColor = Color.Transparent });
            this.Controls.Add(header);

            var split = new SplitContainer { Dock = DockStyle.Fill, BackColor = clrPrimary };
            this.Controls.Add(split); split.BringToFront();
            this.Load += (s, e) => { try { if (split.Width > 500) split.SplitterDistance = 280; } catch { } };

            var fp = new Panel { Dock = DockStyle.Fill, BackColor = clrSecondary, Padding = new Padding(15) };
            split.Panel1.Controls.Add(fp);
            int y = 15;
            fp.Controls.Add(new Label { Text = "👨‍🏫  THÔNG TIN GIÁO VIÊN", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = clrAccent, Location = new Point(15, y), Size = new Size(245, 22), BackColor = Color.Transparent });
            y += 35;
            txtMa = AddF(fp, "Mã Giáo Viên *", ref y);
            txtTen = AddF(fp, "Họ và Tên *", ref y);
            txtEmail = AddF(fp, "Email", ref y);
            txtSdt = AddF(fp, "Số Điện Thoại", ref y);

            lblStatus = new Label { Font = new Font("Segoe UI", 8.5F), ForeColor = clrAccent2, Location = new Point(15, y), Size = new Size(245, 20), BackColor = Color.Transparent };
            fp.Controls.Add(lblStatus); y += 28;

            var b1 = Btn("➕ THÊM", clrAccent2, 15, y, 118, 34);
            var b2 = Btn("✏️ SỬA", clrAccent, 140, y, 118, 34);
            fp.Controls.Add(b1); fp.Controls.Add(b2); y += 44;
            var b3 = Btn("🗑️ XÓA", clrAccent4, 15, y, 243, 34);
            fp.Controls.Add(b3);

            b1.Click += (s, e) => { try { DatabaseHelper.ExecuteNonQuery("INSERT INTO GIAO_VIEN VALUES(:m,:t,:e,:s,'CNTT',SYSDATE)", new[] { new OracleParameter("m", txtMa.Text), new OracleParameter("t", txtTen.Text), new OracleParameter("e", txtEmail.Text), new OracleParameter("s", txtSdt.Text) }); lblStatus.Text = "✅ Thêm thành công!"; LoadData(); } catch (Exception ex) { lblStatus.Text = "❌ " + ex.Message; lblStatus.ForeColor = clrAccent4; } };
            b2.Click += (s, e) => { try { DatabaseHelper.ExecuteNonQuery("UPDATE GIAO_VIEN SET HO_TEN=:t,EMAIL=:e,SDT=:s WHERE MA_GV=:m", new[] { new OracleParameter("t", txtTen.Text), new OracleParameter("e", txtEmail.Text), new OracleParameter("s", txtSdt.Text), new OracleParameter("m", txtMa.Text) }); lblStatus.Text = "✅ Cập nhật!"; LoadData(); } catch (Exception ex) { lblStatus.Text = "❌ " + ex.Message; } };
            b3.Click += (s, e) => { if (MessageBox.Show("Xóa giáo viên?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) { try { DatabaseHelper.ExecuteNonQuery("DELETE FROM GIAO_VIEN WHERE MA_GV=:m", new[] { new OracleParameter("m", txtMa.Text) }); LoadData(); } catch { } } };

            var rp = new Panel { Dock = DockStyle.Fill, BackColor = clrPrimary, Padding = new Padding(10) };
            split.Panel2.Controls.Add(rp);
            dgv = new DataGridView { Location = new Point(10, 10), BackgroundColor = clrSecondary, GridColor = clrBorder, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Font = new Font("Segoe UI", 9F), RowHeadersVisible = false, EnableHeadersVisualStyles = false };
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            dgv.Size = new Size(rp.Width - 20, rp.Height - 20);
            dgv.DefaultCellStyle.BackColor = clrSecondary; dgv.DefaultCellStyle.ForeColor = clrText;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, clrAccent.R, clrAccent.G, clrAccent.B); dgv.DefaultCellStyle.SelectionForeColor = clrAccent;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85); dgv.ColumnHeadersDefaultCellStyle.ForeColor = clrAccent; dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36; dgv.RowTemplate.Height = 34; dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 50);
            dgv.CellClick += (s, e) => { if (e.RowIndex < 0) return; txtMa.Text = dgv.Rows[e.RowIndex].Cells[0].Value?.ToString(); txtTen.Text = dgv.Rows[e.RowIndex].Cells[1].Value?.ToString(); txtEmail.Text = dgv.Rows[e.RowIndex].Cells[2].Value?.ToString(); txtSdt.Text = dgv.Rows[e.RowIndex].Cells[3].Value?.ToString(); };
            rp.Controls.Add(dgv);
        }

        private void LoadData()
        {
            try { var dt = DatabaseHelper.ExecuteQuery("SELECT MA_GV, HO_TEN, EMAIL, SDT, MA_KHOA FROM GIAO_VIEN ORDER BY MA_GV"); dgv.DataSource = dt; if (dgv.Columns.Contains("MA_GV")) dgv.Columns["MA_GV"].HeaderText = "Mã GV"; if (dgv.Columns.Contains("HO_TEN")) dgv.Columns["HO_TEN"].HeaderText = "Họ Tên"; if (lblStatus != null) { lblStatus.Text = $"Tổng: {dt.Rows.Count} giáo viên"; lblStatus.ForeColor = clrAccent2; } } catch { }
        }

        private TextBox AddF(Panel p, string lbl, ref int y) { p.Controls.Add(new Label { Text = lbl, Font = new Font("Segoe UI", 8.5F), ForeColor = clrTextMuted, Location = new Point(15, y), Size = new Size(245, 18), BackColor = Color.Transparent }); var tb = new TextBox { Location = new Point(15, y + 18), Size = new Size(245, 28), BackColor = clrInput, ForeColor = clrText, BorderStyle = BorderStyle.FixedSingle }; p.Controls.Add(tb); y += 52; return tb; }
        private Button Btn(string t, Color c, int x, int y, int w, int h) { var b = new Button { Text = t, Location = new Point(x, y), Size = new Size(w, h), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; return b; }
    }

    // ============================================================
    // FormLopKhoa.cs - Quản Lý Lớp & Khoa
    // ============================================================
    public class FormLopKhoa : Form
    {
        private Color clrPrimary = Color.FromArgb(15, 23, 42);
        private Color clrSecondary = Color.FromArgb(30, 41, 59);
        private Color clrAccent = Color.FromArgb(52, 211, 153);
        private Color clrAccent2 = Color.FromArgb(99, 179, 237);
        private Color clrText = Color.FromArgb(241, 245, 249);
        private Color clrBorder = Color.FromArgb(51, 65, 85);
        private DataGridView dgvLop, dgvKhoa;

        public FormLopKhoa()
        {
            this.Text = "QUAN LY LOP & KHOA";
            this.Size = new Size(1200, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrPrimary;
            this.Font = new Font("Segoe UI", 9F);
            BuildUI();
            LoadData();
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
                Text = "QUAN LY LOP & KHOA",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = clrAccent,
                Location = new Point(15, 13),
                Size = new Size(400, 30),
                BackColor = Color.Transparent
            });
            this.Controls.Add(header);

            // LEFT label
            var lblLop = new Panel { Dock = DockStyle.Left, Width = 600, BackColor = clrPrimary };
            this.Controls.Add(lblLop);

            // RIGHT panel
            var pRight = new Panel { Dock = DockStyle.Fill, BackColor = clrPrimary };
            this.Controls.Add(pRight);
            pRight.BringToFront();

            // Build left content
            var lblL = new Label
            {
                Text = "  DANH SACH LOP HOC",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrAccent,
                Dock = DockStyle.Top,
                Height = 34,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            dgvLop = MakeGrid(clrAccent);
            dgvLop.Dock = DockStyle.Fill;
            lblLop.Controls.Add(dgvLop);
            lblLop.Controls.Add(lblL);

            // Build right content
            var lblR = new Label
            {
                Text = "  DANH SACH KHOA",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrAccent2,
                Dock = DockStyle.Top,
                Height = 34,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            dgvKhoa = MakeGrid(clrAccent2);
            dgvKhoa.Dock = DockStyle.Fill;
            pRight.Controls.Add(dgvKhoa);
            pRight.Controls.Add(lblR);
        }

        private void LoadData()
        {
            try
            {
                var dtLop = DatabaseHelper.ExecuteQuery(
                    "SELECT l.MA_LOP, l.TEN_LOP, k.TEN_KHOA, l.NIEN_KHOA, l.SI_SO " +
                    "FROM LOP l LEFT JOIN KHOA k ON l.MA_KHOA=k.MA_KHOA ORDER BY l.MA_LOP");
                dgvLop.DataSource = dtLop;
                if (dgvLop.Columns.Contains("MA_LOP")) dgvLop.Columns["MA_LOP"].HeaderText = "Ma Lop";
                if (dgvLop.Columns.Contains("TEN_LOP")) dgvLop.Columns["TEN_LOP"].HeaderText = "Ten Lop";
                if (dgvLop.Columns.Contains("TEN_KHOA")) dgvLop.Columns["TEN_KHOA"].HeaderText = "Khoa";
                if (dgvLop.Columns.Contains("NIEN_KHOA")) dgvLop.Columns["NIEN_KHOA"].HeaderText = "Nien Khoa";
                if (dgvLop.Columns.Contains("SI_SO")) dgvLop.Columns["SI_SO"].HeaderText = "Si So";
            }
            catch (Exception ex) { MessageBox.Show("Loi Lop: " + ex.Message); }

            try
            {
                var dtKhoa = DatabaseHelper.ExecuteQuery(
                    "SELECT MA_KHOA, TEN_KHOA, MO_TA FROM KHOA ORDER BY MA_KHOA");
                dgvKhoa.DataSource = dtKhoa;
                if (dgvKhoa.Columns.Contains("MA_KHOA")) dgvKhoa.Columns["MA_KHOA"].HeaderText = "Ma Khoa";
                if (dgvKhoa.Columns.Contains("TEN_KHOA")) dgvKhoa.Columns["TEN_KHOA"].HeaderText = "Ten Khoa";
                if (dgvKhoa.Columns.Contains("MO_TA")) dgvKhoa.Columns["MO_TA"].HeaderText = "Mo Ta";
            }
            catch (Exception ex) { MessageBox.Show("Loi Khoa: " + ex.Message); }
        }

        private DataGridView MakeGrid(Color accent)
        {
            var g = new DataGridView
            {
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
                ScrollBars = ScrollBars.Both
            };
            g.DefaultCellStyle.BackColor = clrSecondary;
            g.DefaultCellStyle.ForeColor = clrText;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, accent.R, accent.G, accent.B);
            g.DefaultCellStyle.SelectionForeColor = accent;
            g.DefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.ForeColor = accent;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.ColumnHeadersHeight = 36; g.RowTemplate.Height = 34;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 50);
            return g;
        }
    }

    // ============================================================
    // FormBaoCao.cs - Báo Cáo & Thống Kê
    // ============================================================
    public class FormBaoCao : Form
    {
        private Color clrPrimary = Color.FromArgb(15, 23, 42);
        private Color clrSecondary = Color.FromArgb(30, 41, 59);
        private Color clrAccent = Color.FromArgb(99, 179, 237);
        private Color clrAccent2 = Color.FromArgb(16, 185, 129);
        private Color clrAccent3 = Color.FromArgb(245, 158, 11);
        private Color clrAccent4 = Color.FromArgb(239, 68, 68);
        private Color clrText = Color.FromArgb(241, 245, 249);
        private Color clrTextMuted = Color.FromArgb(148, 163, 184);
        private Color clrBorder = Color.FromArgb(51, 65, 85);
        private DataGridView dgv;
        private ComboBox cboBaoCao;
        private Label lblStatus;

        public FormBaoCao()
        {
            this.Text = "📊  BÁO CÁO & THỐNG KÊ";
            this.Size = new Size(1050, 680); this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrPrimary; this.Font = new Font("Segoe UI", 9F);
            BuildUI();
        }

        private void BuildUI()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = clrSecondary };
            header.Paint += (s, e) => { e.Graphics.DrawLine(new Pen(clrAccent, 2), 0, 54, header.Width, 54); e.Graphics.FillRectangle(new SolidBrush(clrAccent), 0, 0, 5, 55); };
            header.Controls.Add(new Label { Text = "📊   BÁO CÁO & THỐNG KÊ", Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = clrAccent, Location = new Point(15, 13), Size = new Size(400, 30), BackColor = Color.Transparent });
            this.Controls.Add(header);

            // Stats bar - compact
            var statsBar = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = clrPrimary };
            var statItems = new (string label, string sql, Color clr)[]
            {
                ("Tong SV",      "SELECT COUNT(*) FROM SINH_VIEN",  clrAccent),
                ("Co Mat",       "SELECT COUNT(*) FROM DIEM_DANH WHERE TRANG_THAI IN ('Co mat','Co mat')",  clrAccent2),
                ("Vang Mat",     "SELECT COUNT(*) FROM DIEM_DANH WHERE TRANG_THAI IN ('Vang mat','Vang mat')", clrAccent4),
                ("Tong Mon Hoc", "SELECT COUNT(*) FROM MON_HOC",   clrAccent3),
            };
            int sw = (1000 - 30) / statItems.Length;
            int sx2 = 10;
            foreach (var si in statItems)
            {
                string val = "0";
                try { var dtS = DatabaseHelper.ExecuteQuery(si.sql); val = dtS.Rows[0][0].ToString(); } catch { }
                var card = new Panel { Location = new Point(sx2, 8), Size = new Size(sw - 8, 58), BackColor = clrSecondary, Anchor = AnchorStyles.Top | AnchorStyles.Left };
                var clr2 = si.clr;
                card.Paint += (s2, e2) => {
                    e2.Graphics.FillRectangle(new SolidBrush(clr2), 0, 0, 4, card.Height);
                    e2.Graphics.DrawRectangle(new Pen(clrBorder), 0, 0, card.Width - 1, card.Height - 1);
                };
                card.Controls.Add(new Label { Text = val, Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = si.clr, Location = new Point(12, 5), Size = new Size(120, 32), BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = si.label, Font = new Font("Segoe UI", 8.5F), ForeColor = clrTextMuted, Location = new Point(12, 36), Size = new Size(180, 16), BackColor = Color.Transparent });
                statsBar.Controls.Add(card);
                sx2 += sw;
            }
            this.Controls.Add(statsBar);

            // Filter bar
            var fb = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = clrPrimary };
            fb.Controls.Add(new Label { Text = "Loại Báo Cáo:", Font = new Font("Segoe UI", 9F), ForeColor = clrTextMuted, Location = new Point(10, 15), Size = new Size(110, 22), BackColor = Color.Transparent });
            cboBaoCao = new ComboBox { Location = new Point(125, 12), Size = new Size(280, 28), BackColor = Color.FromArgb(30, 41, 59), ForeColor = clrText, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList };
            cboBaoCao.Items.AddRange(new object[] { "Tổng hợp điểm danh theo sinh viên", "Thống kê vắng mặt theo lớp", "Danh sách điểm danh hôm nay", "Tỷ lệ chuyên cần theo môn học" });
            cboBaoCao.SelectedIndex = 0;
            fb.Controls.Add(cboBaoCao);
            var btnXem = new Button { Text = "📊 Xem Báo Cáo", Location = new Point(420, 12), Size = new Size(140, 30), BackColor = clrAccent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnXem.FlatAppearance.BorderSize = 0; btnXem.Click += (s, e) => LoadReport();
            fb.Controls.Add(btnXem);
            lblStatus = new Label { Font = new Font("Segoe UI", 9F), ForeColor = clrAccent2, Location = new Point(575, 17), Size = new Size(300, 22), BackColor = Color.Transparent };
            fb.Controls.Add(lblStatus);
            this.Controls.Add(fb);

            // Grid - Dock Fill để scroll được
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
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
                ScrollBars = ScrollBars.Both
            };
            dgv.DefaultCellStyle.BackColor = clrSecondary; dgv.DefaultCellStyle.ForeColor = clrText;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, clrAccent.R, clrAccent.G, clrAccent.B);
            dgv.DefaultCellStyle.SelectionForeColor = clrAccent;
            dgv.DefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = clrAccent;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 38; dgv.RowTemplate.Height = 36;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 50);
            this.Controls.Add(dgv);
            dgv.BringToFront();

            LoadReport();
        }

        private void LoadReport()
        {
            string sql = "";
            switch (cboBaoCao.SelectedIndex)
            {
                case 0: sql = @"SELECT sv.MA_SV ""Ma SV"", sv.HO_TEN ""Ho va Ten"", l.TEN_LOP ""Lop"",
                    SUM(CASE dd.TRANG_THAI WHEN 'Co mat' THEN 1 WHEN 'Có mặt' THEN 1 ELSE 0 END) ""Co Mat"",
                    SUM(CASE dd.TRANG_THAI WHEN 'Vang mat' THEN 1 WHEN 'Vắng mặt' THEN 1 ELSE 0 END) ""Vang Mat"",
                    SUM(CASE dd.TRANG_THAI WHEN 'Muon' THEN 1 WHEN 'Muộn' THEN 1 ELSE 0 END) ""Muon"",
                    COUNT(dd.MA_DD) ""Tong Buoi""
                    FROM SINH_VIEN sv LEFT JOIN DIEM_DANH dd ON sv.MA_SV=dd.MA_SV
                    LEFT JOIN LOP l ON sv.MA_LOP=l.MA_LOP
                    GROUP BY sv.MA_SV, sv.HO_TEN, l.TEN_LOP ORDER BY sv.MA_SV"; break;
                case 1: sql = @"SELECT l.TEN_LOP ""Ten Lop"", COUNT(DISTINCT sv.MA_SV) ""Tong SV"",
                    SUM(CASE dd.TRANG_THAI WHEN 'Vang mat' THEN 1 WHEN 'Vắng mặt' THEN 1 ELSE 0 END) ""Tong Vang""
                    FROM LOP l LEFT JOIN SINH_VIEN sv ON l.MA_LOP=sv.MA_LOP
                    LEFT JOIN DIEM_DANH dd ON sv.MA_SV=dd.MA_SV
                    GROUP BY l.TEN_LOP ORDER BY l.TEN_LOP"; break;
                case 2: sql = @"SELECT sv.MA_SV ""Ma SV"", sv.HO_TEN ""Ho va Ten"", l.TEN_LOP ""Lop"",
                    dd.TRANG_THAI ""Trang Thai"",
                    TO_CHAR(dd.THOI_GIAN_DD,'DD/MM/YYYY HH24:MI') ""Thoi Gian""
                    FROM DIEM_DANH dd JOIN SINH_VIEN sv ON dd.MA_SV=sv.MA_SV
                    LEFT JOIN LOP l ON sv.MA_LOP=l.MA_LOP
                    WHERE TRUNC(dd.THOI_GIAN_DD) = TRUNC(SYSDATE)
                    ORDER BY dd.MA_DD DESC"; break;
                default: sql = @"SELECT sv.MA_SV ""Ma SV"", sv.HO_TEN ""Ho va Ten"",
                    l.TEN_LOP ""Lop"", sv.SDT ""SDT"", sv.EMAIL ""Email""
                    FROM SINH_VIEN sv LEFT JOIN LOP l ON sv.MA_LOP=l.MA_LOP ORDER BY sv.MA_SV"; break;
            }

            try
            {
                var dt = DatabaseHelper.ExecuteQuery(sql);
                dgv.DataSource = dt;
                lblStatus.Text = $"✅  {dt.Rows.Count} bản ghi";
                lblStatus.ForeColor = clrAccent2;
            }
            catch (Exception ex) { lblStatus.Text = "❌  " + ex.Message; lblStatus.ForeColor = clrAccent4; }
        }
    }
}