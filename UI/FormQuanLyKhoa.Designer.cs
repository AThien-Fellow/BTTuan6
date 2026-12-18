namespace UI
{
     partial class FormQuanLyKhoa_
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
            dgvKhoa = new DataGridView();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.Location = new Point(240, 27);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(262, 37);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "DANH SÁCH KHOA";
            // 
            // dgvKhoa
            // 
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.AllowUserToDeleteRows = false;
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoa.ColumnHeadersHeight = 29;
            dgvKhoa.Location = new Point(29, 100);
            dgvKhoa.Margin = new Padding(3, 4, 3, 4);
            dgvKhoa.MultiSelect = false;
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.ReadOnly = true;
            dgvKhoa.RowHeadersVisible = false;
            dgvKhoa.RowHeadersWidth = 51;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.Size = new Size(686, 360);
            dgvKhoa.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(29, 493);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(114, 47);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(160, 493);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(114, 47);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(291, 493);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(114, 47);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(423, 493);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(114, 47);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            // 
            // btnDong
            // 
            btnDong.Location = new Point(554, 493);
            btnDong.Margin = new Padding(3, 4, 3, 4);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(160, 47);
            btnDong.TabIndex = 6;
            btnDong.Text = "Đóng";
            // 
            // FormQuanLyKhoa_
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 600);
            Controls.Add(lblTieuDe);
            Controls.Add(dgvKhoa);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormQuanLyKhoa_";
            StartPosition = FormStartPosition.CenterParent;
            Text = "QUẢN LÝ KHOA";
            Load += FormQuanLyKhoa__Load;
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private DataGridView dgvKhoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnDong;
    }
}