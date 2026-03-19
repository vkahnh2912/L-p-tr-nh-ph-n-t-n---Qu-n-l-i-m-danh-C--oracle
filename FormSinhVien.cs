using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace QuanLyDiemDanh
{
    public class FormSinhVien : Form
    {
        private Color clrPrimary = Color.FromArgb(15, 23, 42);
        private Color clrSecondary = Color.FromArgb(30, 41, 59);
        private Color clrAccent = Color.FromArgb(56, 189, 248);
        private Color clrAccent2 = Color.FromArgb(16, 185, 129);
        private Color clrAccent4 = Color.FromArgb(239, 68, 68);
        private Color clrText = Color.FromArgb(241, 245, 249);
        private Color clrTextMuted = Color.FromArgb(148, 163, 184);
        private Color clrBorder = Color.FromArgb(51, 65, 85);
        private Color clrInput = Color.FromArgb(15, 23, 42);

        private DataGridView dgv;
        private TextBox txtMaSV, txtHoTen, txtNgaySinh, txtDiaChi, txtEmail, txtSDT, txtSearch;
        private ComboBox cboGioiTinh, cboLop;
        private Label lblStatus;

        public FormSinhVien()
        {
            this.Text = "QUAN LY SINH VIEN";
            this.Size = new Size(1300, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = clrPrimary;
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(1100, 600);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            // HEADER
            var header = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = clrSecondary };
            header.Paint += (s, e) => {
                e.Graphics.FillRectangle(new SolidBrush(clrAccent), 0, 0, 5, 55);
                e.Graphics.DrawLine(new Pen(clrAccent, 2), 0, 54, header.Width, 54);
            };
            header.Controls.Add(new Label
            {
                Text = "QUAN LY SINH VIEN",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = clrAccent,
                Location = new Point(15, 13),
                Size = new Size(400, 30),
                BackColor = Color.Transparent
            });
            this.Controls.Add(header);

            // SEARCH
            var sBar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = clrPrimary };
            txtSearch = new TextBox
            {
                Location = new Point(10, 10),
                Size = new Size(300, 26),
                BackColor = clrSecondary,
                ForeColor = clrText,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F)
            };
            sBar.Controls.Add(txtSearch);
            var bTK = MakeBtn("Tim Kiem", clrAccent, 320, 10, 90, 26);
            bTK.Click += (s, e) => TimKiem();
            sBar.Controls.Add(bTK);
            var bRL = MakeBtn("Tai Lai", Color.FromArgb(71, 85, 105), 420, 10, 80, 26);
            bRL.Click += (s, e) => { txtSearch.Text = ""; LoadData(); };
            sBar.Controls.Add(bRL);
            lblStatus = new Label
            {
                Location = new Point(515, 13),
                Size = new Size(500, 22),
                Font = new Font("Segoe UI", 9F),
                ForeColor = clrAccent2,
                BackColor = Color.Transparent
            };
            sBar.Controls.Add(lblStatus);
            this.Controls.Add(sBar);

            // LEFT PANEL - form nhap lieu
            var pL = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = clrSecondary };
            pL.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrBorder), pL.Width - 1, 0, pL.Width - 1, pL.Height);
            this.Controls.Add(pL);
            BuildForm(pL);

            // RIGHT PANEL - datagridview
            var pR = new Panel { Dock = DockStyle.Fill, BackColor = clrPrimary };
            this.Controls.Add(pR);
            pR.BringToFront();
            BuildGrid(pR);
        }

        private void BuildForm(Panel p)
        {
            int y = 12;
            p.Controls.Add(new Label
            {
                Text = "THONG TIN SINH VIEN",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = clrAccent,
                Location = new Point(12, y),
                Size = new Size(310, 22),
                BackColor = Color.Transparent
            });
            y += 32;

            txtMaSV = AddF(p, "Ma Sinh Vien *", ref y);
            txtHoTen = AddF(p, "Ho va Ten *", ref y);
            txtNgaySinh = AddF(p, "Ngay Sinh dd/MM/yyyy", ref y);

            AddLbl(p, "Gioi Tinh", y);
            cboGioiTinh = new ComboBox
            {
                Location = new Point(12, y + 17),
                Size = new Size(310, 26),
                BackColor = clrInput,
                ForeColor = clrText,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nu" }); cboGioiTinh.SelectedIndex = 0;
            p.Controls.Add(cboGioiTinh); y += 48;

            AddLbl(p, "Lop Hoc", y);
            cboLop = new ComboBox
            {
                Location = new Point(12, y + 17),
                Size = new Size(310, 26),
                BackColor = clrInput,
                ForeColor = clrText,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            try
            {
                var dt = DatabaseHelper.ExecuteQuery("SELECT MA_LOP, TEN_LOP FROM LOP ORDER BY MA_LOP");
                cboLop.DataSource = dt; cboLop.DisplayMember = "TEN_LOP"; cboLop.ValueMember = "MA_LOP";
            }
            catch { }
            p.Controls.Add(cboLop); y += 48;

            txtDiaChi = AddF(p, "Dia Chi", ref y);
            txtEmail = AddF(p, "Email", ref y);
            txtSDT = AddF(p, "So Dien Thoai", ref y);
            y += 6;

            var b1 = MakeBtn("+ THEM MOI", clrAccent2, 12, y, 150, 36);
            b1.Font = new Font("Segoe UI", 9F, FontStyle.Bold); b1.Click += (s, e) => ThemSV(); p.Controls.Add(b1);
            var b2 = MakeBtn("CAP NHAT", clrAccent, 168, y, 150, 36);
            b2.Font = new Font("Segoe UI", 9F, FontStyle.Bold); b2.Click += (s, e) => SuaSV(); p.Controls.Add(b2);
            y += 44;
            var b3 = MakeBtn("XOA SINH VIEN", clrAccent4, 12, y, 306, 36);
            b3.Font = new Font("Segoe UI", 9F, FontStyle.Bold); b3.Click += (s, e) => XoaSV(); p.Controls.Add(b3);
        }

        private void BuildGrid(Panel p)
        {
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = clrSecondary,
                GridColor = clrBorder,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9F),
                ScrollBars = ScrollBars.Both,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.DefaultCellStyle.BackColor = clrSecondary;
            dgv.DefaultCellStyle.ForeColor = clrText;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, clrAccent.R, clrAccent.G, clrAccent.B);
            dgv.DefaultCellStyle.SelectionForeColor = clrAccent;
            dgv.DefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = clrAccent;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 38;
            dgv.RowTemplate.Height = 36;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(20, 30, 48);
            dgv.CellClick += Dgv_Click;
            p.Controls.Add(dgv);
        }

        private void Dgv_Click(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            txtMaSV.Text = row.Cells[0].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells[1].Value?.ToString() ?? "";
            txtNgaySinh.Text = row.Cells[2].Value?.ToString() ?? "";
            string gt = row.Cells[3].Value?.ToString() ?? "Nam";
            cboGioiTinh.SelectedItem = gt;
            txtSDT.Text = row.Cells[5].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells[6].Value?.ToString() ?? "";
            txtDiaChi.Text = row.Cells[7].Value?.ToString() ?? "";
        }

        private void LoadData(string filter = "")
        {
            try
            {
                string sql = @"SELECT sv.MA_SV, sv.HO_TEN,
                    TO_CHAR(sv.NGAY_SINH,'DD/MM/YYYY') NGAY_SINH,
                    sv.GIOI_TINH, l.TEN_LOP,
                    sv.SDT, sv.EMAIL, sv.DIA_CHI,
                    CASE sv.TRANG_THAI WHEN 1 THEN 'Dang hoc' ELSE 'Nghi hoc' END TT
                FROM SINH_VIEN sv LEFT JOIN LOP l ON sv.MA_LOP=l.MA_LOP";
                if (!string.IsNullOrEmpty(filter))
                    sql += " WHERE UPPER(sv.MA_SV) LIKE :f OR UPPER(sv.HO_TEN) LIKE :f";
                sql += " ORDER BY sv.MA_SV";
                OracleParameter[] ps = string.IsNullOrEmpty(filter) ? null :
                    new[] { new OracleParameter("f", "%" + filter.ToUpper() + "%") };
                var dt = DatabaseHelper.ExecuteQuery(sql, ps);
                dgv.DataSource = dt;

                // Header
                string[] headers = { "Ma SV", "Ho va Ten", "Ngay Sinh", "Gioi Tinh", "Lop", "SDT", "Email", "Dia Chi", "Trang Thai" };
                int[] fills = { 8, 18, 10, 7, 13, 10, 20, 0, 9 };
                int[] mins = { 70, 140, 88, 55, 100, 88, 150, 0, 80 };
                for (int i = 0; i < dgv.Columns.Count && i < headers.Length; i++)
                {
                    dgv.Columns[i].HeaderText = headers[i];
                    if (fills[i] == 0) { dgv.Columns[i].Visible = false; continue; }
                    dgv.Columns[i].FillWeight = fills[i];
                    dgv.Columns[i].MinimumWidth = mins[i];
                }

                lblStatus.Text = $"Tong: {dt.Rows.Count} sinh vien";
                lblStatus.ForeColor = clrAccent2;
            }
            catch (Exception ex) { lblStatus.Text = "Loi: " + ex.Message; lblStatus.ForeColor = clrAccent4; }
        }

        private void TimKiem() { LoadData(txtSearch.Text.Trim()); }

        private void ThemSV()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text)) { ShowMsg("Nhap Ma SV!", false); return; }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO SINH_VIEN(MA_SV,HO_TEN,NGAY_SINH,GIOI_TINH,DIA_CHI,EMAIL,SDT,MA_LOP,TRANG_THAI,NGAY_TAO) VALUES(:a,:b,TO_DATE(:c,'DD/MM/YYYY'),:d,:e,:f,:g,:h,1,SYSDATE)",
                    new[]{new OracleParameter("a",txtMaSV.Text.Trim()),new OracleParameter("b",txtHoTen.Text.Trim()),
                          new OracleParameter("c",txtNgaySinh.Text.Trim()),new OracleParameter("d",cboGioiTinh.Text),
                          new OracleParameter("e",txtDiaChi.Text.Trim()),new OracleParameter("f",txtEmail.Text.Trim()),
                          new OracleParameter("g",txtSDT.Text.Trim()),new OracleParameter("h",cboLop.SelectedValue?.ToString()??"")});
                ShowMsg("Them thanh cong!", true); ClearForm(); LoadData();
            }
            catch (Exception ex) { ShowMsg("Loi: " + ex.Message, false); }
        }

        private void SuaSV()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text)) { ShowMsg("Chon sinh vien!", false); return; }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE SINH_VIEN SET HO_TEN=:b,NGAY_SINH=TO_DATE(:c,'DD/MM/YYYY'),GIOI_TINH=:d,DIA_CHI=:e,EMAIL=:f,SDT=:g,MA_LOP=:h WHERE MA_SV=:a",
                    new[]{new OracleParameter("b",txtHoTen.Text.Trim()),new OracleParameter("c",txtNgaySinh.Text.Trim()),
                          new OracleParameter("d",cboGioiTinh.Text),new OracleParameter("e",txtDiaChi.Text.Trim()),
                          new OracleParameter("f",txtEmail.Text.Trim()),new OracleParameter("g",txtSDT.Text.Trim()),
                          new OracleParameter("h",cboLop.SelectedValue?.ToString()??""),new OracleParameter("a",txtMaSV.Text.Trim())});
                ShowMsg("Cap nhat thanh cong!", true); LoadData();
            }
            catch (Exception ex) { ShowMsg("Loi: " + ex.Message, false); }
        }

        private void XoaSV()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text)) { ShowMsg("Chon sinh vien!", false); return; }
            if (MessageBox.Show("Xoa sinh vien [" + txtMaSV.Text + "]?", "Xac nhan", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM SINH_VIEN WHERE MA_SV=:a", new[] { new OracleParameter("a", txtMaSV.Text.Trim()) });
                ShowMsg("Da xoa!", true); ClearForm(); LoadData();
            }
            catch (Exception ex) { ShowMsg("Loi: " + ex.Message, false); }
        }

        private TextBox AddF(Panel p, string lbl, ref int y)
        {
            AddLbl(p, lbl, y);
            var tb = new TextBox
            {
                Location = new Point(12, y + 17),
                Size = new Size(310, 26),
                BackColor = clrInput,
                ForeColor = clrText,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F)
            };
            p.Controls.Add(tb); y += 48; return tb;
        }
        private void AddLbl(Panel p, string t, int y) =>
            p.Controls.Add(new Label
            {
                Text = t,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = clrTextMuted,
                Location = new Point(12, y),
                Size = new Size(310, 16),
                BackColor = Color.Transparent
            });
        private Button MakeBtn(string t, Color c, int x, int y, int w, int h)
        {
            var b = new Button
            {
                Text = t,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = c,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0; return b;
        }
        private void ShowMsg(string m, bool ok) { lblStatus.Text = m; lblStatus.ForeColor = ok ? clrAccent2 : clrAccent4; }
        private void ClearForm() { txtMaSV.Text = txtHoTen.Text = txtNgaySinh.Text = txtDiaChi.Text = txtEmail.Text = txtSDT.Text = ""; cboGioiTinh.SelectedIndex = 0; }
    }
}