using static System.Net.Mime.MediaTypeNames;

namespace UI
{
    partial class FormThemKhoa_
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
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();

            // FormThemKhoa
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 200);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Text = "THÔNG TIN KHOA";

            // Tiêu đề
            lblTieuDe.Text = "THÔNG TIN KHOA";
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(125, 20);

            // Nhãn tên khoa
            lblTenKhoa.Text = "Tên khoa:";
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Location = new Point(30, 85);

            // Ô nhập tên khoa
            txtTenKhoa.Location = new Point(115, 80);
            txtTenKhoa.Size = new Size(280, 27);

            // Nút Lưu
            btnLuu.Text = "Lưu";
            btnLuu.Location = new Point(115, 135);
            btnLuu.Size = new Size(100, 35);
            btnLuu.DialogResult = DialogResult.None;

            // Nút Hủy
            btnHuy.Text = "Hủy";
            btnHuy.Location = new Point(230, 135);
            btnHuy.Size = new Size(100, 35);
            btnHuy.DialogResult = DialogResult.Cancel;

            AcceptButton = btnLuu;
            CancelButton = btnHuy;

            Controls.Add(lblTieuDe);
            Controls.Add(lblTenKhoa);
            Controls.Add(txtTenKhoa);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);

            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private Label lblTenKhoa;
        private TextBox txtTenKhoa;
        private Button btnLuu;
        private Button btnHuy;
    }
}