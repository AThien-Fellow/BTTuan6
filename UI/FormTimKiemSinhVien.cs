
using BLL;
using DAL.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class FormTimKiemSinhVien : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();

        public FormTimKiemSinhVien()
        {
            InitializeComponent();

            // Gắn sự kiện các nút
            btnTimKiem.Click += btnTimKiem_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnDong.Click += btnDong_Click;

            // Gắn sự kiện Load
            Load += FormTimKiemSinhVien_Load;
        }

        // 1. Khi mở Form
        private void FormTimKiemSinhVien_Load(object sender, EventArgs e)
        {
            TaiDanhSachKhoa();
        }

        // 2. Tải danh sách khoa vào ComboBox
        private void TaiDanhSachKhoa()
        {
            try
            {
                var danhSachKhoa = khoaBLL.LayDanhSach();

                // Thêm lựa chọn tất cả khoa
                danhSachKhoa.Insert(0, new Khoa
                {
                    Id = 0,
                    TenKhoa = "Tất cả khoa"
                });

                cboKhoa.DataSource = danhSachKhoa;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";
                cboKhoa.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải danh sách khoa");
            }
        }

        // 3. Nút Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTuKhoa.Text.Trim();

                // Lấy Id khoa
                int? khoaId = null;

                if (cboKhoa.SelectedValue != null)
                {
                    int id = Convert.ToInt32(cboKhoa.SelectedValue);

                    if (id != 0)
                        khoaId = id;
                }

                // Lấy khoảng điểm
                double diemTu = Convert.ToDouble(nudDiemTu.Value);
                double diemDen = Convert.ToDouble(nudDiemDen.Value);

                if (diemTu > diemDen)
                {
                    MessageBox.Show(
                        "Điểm từ không được lớn hơn điểm đến!"
                    );
                    return;
                }

                bool baoGomChuaCoDiem =
                    chkBaoGomChuaCoDiem.Checked;

                // Gọi BLL
                var ketQua = sinhVienBLL.TimKiem(
                    tuKhoa,
                    khoaId,
                    diemTu,
                    diemDen,
                    baoGomChuaCoDiem
                );

                // Hiển thị kết quả
                dgvKetQua.DataSource = null;
                dgvKetQua.DataSource = ketQua;

                // Đặt tên cột
                if (dgvKetQua.Columns.Contains("Id"))
                    dgvKetQua.Columns["Id"].HeaderText = "ID";

                if (dgvKetQua.Columns.Contains("MaSV"))
                    dgvKetQua.Columns["MaSV"].HeaderText = "Mã sinh viên";

                if (dgvKetQua.Columns.Contains("HoTen"))
                    dgvKetQua.Columns["HoTen"].HeaderText = "Họ tên";

                if (dgvKetQua.Columns.Contains("NgaySinh"))
                    dgvKetQua.Columns["NgaySinh"].HeaderText = "Ngày sinh";

                if (dgvKetQua.Columns.Contains("GioiTinh"))
                    dgvKetQua.Columns["GioiTinh"].HeaderText = "Giới tính";

                if (dgvKetQua.Columns.Contains("DiemTB"))
                    dgvKetQua.Columns["DiemTB"].HeaderText = "Điểm trung bình";

                if (dgvKetQua.Columns.Contains("KhoaId"))
                    dgvKetQua.Columns["KhoaId"].Visible = false;

                if (dgvKetQua.Columns.Contains("Khoa"))
                    dgvKetQua.Columns["Khoa"].Visible = false;

                MessageBox.Show(
                    $"Tìm thấy {ketQua.Count} sinh viên.",
                    "Kết quả tìm kiếm"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tìm kiếm");
            }
        }

        // 4. Nút Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();

            nudDiemTu.Value = 0;
            nudDiemDen.Value = 10;

            chkBaoGomChuaCoDiem.Checked = false;

            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;

            dgvKetQua.DataSource = null;
        }

        // 5. Nút Đóng
        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
