namespace UI
{
    partial class FormTimKiemSinhVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            grpTieuChi = new GroupBox();
            lblTuKhoa = new Label();
            txtTuKhoa = new TextBox();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            lblDiemTu = new Label();
            nudDiemTu = new NumericUpDown();
            lblDiemDen = new Label();
            nudDiemDen = new NumericUpDown();
            chkBaoGomChuaCoDiem = new CheckBox();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            dgvKetQua = new DataGridView();

            grpTieuChi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiemTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiemDen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();

            // FormTimKiemSinhVien
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterParent;
            Text = "TÌM KIẾM SINH VIÊN";

            // Tiêu đề
            lblTieuDe.Text = "TÌM KIẾM SINH VIÊN";
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(340, 20);

            // GroupBox tiêu chí
            grpTieuChi.Text = "Tiêu chí tìm kiếm";
            grpTieuChi.Location = new Point(25, 70);
            grpTieuChi.Size = new Size(900, 200);

            // Từ khóa
            lblTuKhoa.Text = "Mã SV / Họ tên:";
            lblTuKhoa.AutoSize = true;
            lblTuKhoa.Location = new Point(20, 40);

            txtTuKhoa.Location = new Point(145, 35);
            txtTuKhoa.Size = new Size(300, 27);

            // Khoa
            lblKhoa.Text = "Khoa:";
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(490, 40);

            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Location = new Point(565, 35);
            cboKhoa.Size = new Size(300, 28);

            // Điểm từ
            lblDiemTu.Text = "Điểm từ:";
            lblDiemTu.AutoSize = true;
            lblDiemTu.Location = new Point(20, 90);

            nudDiemTu.DecimalPlaces = 1;
            nudDiemTu.Minimum = 0;
            nudDiemTu.Maximum = 10;
            nudDiemTu.Increment = 0.5M;
            nudDiemTu.Location = new Point(145, 85);
            nudDiemTu.Size = new Size(120, 27);

            // Điểm đến
            lblDiemDen.Text = "Điểm đến:";
            lblDiemDen.AutoSize = true;
            lblDiemDen.Location = new Point(300, 90);

            nudDiemDen.DecimalPlaces = 1;
            nudDiemDen.Minimum = 0;
            nudDiemDen.Maximum = 10;
            nudDiemDen.Value = 10;
            nudDiemDen.Increment = 0.5M;
            nudDiemDen.Location = new Point(390, 85);
            nudDiemDen.Size = new Size(120, 27);

            // Bao gồm sinh viên chưa có điểm
            chkBaoGomChuaCoDiem.Text = "Bao gồm sinh viên chưa có điểm";
            chkBaoGomChuaCoDiem.AutoSize = true;
            chkBaoGomChuaCoDiem.Location = new Point(20, 140);

            // Nút tìm kiếm
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Location = new Point(565, 130);
            btnTimKiem.Size = new Size(100, 35);

            // Nút làm mới
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Location = new Point(680, 130);
            btnLamMoi.Size = new Size(100, 35);

            // Nút đóng
            btnDong.Text = "Đóng";
            btnDong.Location = new Point(795, 130);
            btnDong.Size = new Size(80, 35);

            grpTieuChi.Controls.AddRange(new Control[]
            {
                lblTuKhoa, txtTuKhoa,
                lblKhoa, cboKhoa,
                lblDiemTu, nudDiemTu,
                lblDiemDen, nudDiemDen,
                chkBaoGomChuaCoDiem,
                btnTimKiem, btnLamMoi, btnDong
            });

            // DataGridView kết quả
            dgvKetQua.Location = new Point(25, 295);
            dgvKetQua.Size = new Size(900, 275);
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.ReadOnly = true;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.MultiSelect = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.RowHeadersVisible = false;

            Controls.Add(lblTieuDe);
            Controls.Add(grpTieuChi);
            Controls.Add(dgvKetQua);

            grpTieuChi.ResumeLayout(false);
            grpTieuChi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDiemTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiemDen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private GroupBox grpTieuChi;
        private Label lblTuKhoa;
        private TextBox txtTuKhoa;
        private Label lblKhoa;
        private ComboBox cboKhoa;
        private Label lblDiemTu;
        private NumericUpDown nudDiemTu;
        private Label lblDiemDen;
        private NumericUpDown nudDiemDen;
        private CheckBox chkBaoGomChuaCoDiem;
        private Button btnTimKiem;
        private Button btnLamMoi;
        private Button btnDong;
        private DataGridView dgvKetQua;
    }
}