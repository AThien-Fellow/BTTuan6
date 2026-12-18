
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormThemKhoa_ : Form
    {
        // Lấy tên khoa từ Form này
        public string TenKhoa
        {
            get { return txtTenKhoa.Text.Trim(); }
        }

        // Constructor dùng khi thêm khoa
        public FormThemKhoa_()
        {
            InitializeComponent();

            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
        }

        // Constructor dùng khi sửa khoa
        public FormThemKhoa_(string tenKhoa) : this()
        {
            txtTenKhoa.Text = tenKhoa;
        }

        // Sự kiện nút Lưu
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhoa.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên khoa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTenKhoa.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        // Sự kiện nút Hủy
        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
