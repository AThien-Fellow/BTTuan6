
using BLL;
using DAL.Models;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormQuanLyKhoa_ : Form
    {
        private readonly KhoaBLL khoaBLL = new KhoaBLL();

        public FormQuanLyKhoa_()
        {
            InitializeComponent();

            // Gắn sự kiện cho 3 nút chưa có trong Designer
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnDong.Click += btnDong_Click;
        }

        // 1. Khi mở Form
        private void FormQuanLyKhoa__Load(object sender, EventArgs e)
        {
            TaiDanhSachKhoa();
        }

        // 2. Tải danh sách khoa
        private void TaiDanhSachKhoa()
        {
            try
            {
                dgvKhoa.DataSource = null;
                dgvKhoa.DataSource = khoaBLL.LayDanhSach();

                // Chỉ hiển thị các cột cần thiết
                dgvKhoa.Columns["Id"].HeaderText = "Mã khoa";
                dgvKhoa.Columns["TenKhoa"].HeaderText = "Tên khoa";

                // Không hiển thị danh sách sinh viên trong khoa
                if (dgvKhoa.Columns.Contains("DanhSachSinhVien"))
                {
                    dgvKhoa.Columns["DanhSachSinhVien"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải dữ liệu");
            }
        }

        // 3. Lấy Id khoa đang chọn
        private int? LayIdKhoaDangChon()
        {
            if (dgvKhoa.CurrentRow == null)
                return null;

            if (dgvKhoa.CurrentRow.DataBoundItem is Khoa khoa)
                return khoa.Id;

            return null;
        }

        // 4. Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FormThemKhoa_ form = new FormThemKhoa_())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        khoaBLL.ThemMoi(
                            form.TenKhoa,
                            null,
                            null
                        );

                        MessageBox.Show(
                            "Thêm khoa thành công!",
                            "Thông báo"
                        );

                        TaiDanhSachKhoa();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Lỗi thêm khoa");
                    }
                }
            }
        }

        // 5. Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            int? id = LayIdKhoaDangChon();

            if (id == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần sửa!");
                return;
            }

            try
            {
                Khoa khoa = khoaBLL.LayTheoId(id.Value);

                if (khoa == null)
                {
                    MessageBox.Show("Không tìm thấy khoa!");
                    return;
                }

                using (FormThemKhoa_ form = new FormThemKhoa_(khoa.TenKhoa))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        khoaBLL.CapNhat(
                            id.Value,
                            form.TenKhoa,
                            null,
                            null
                        );

                        MessageBox.Show(
                            "Cập nhật khoa thành công!",
                            "Thông báo"
                        );

                        TaiDanhSachKhoa();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật");
            }
        }

        // 6. Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            int? id = LayIdKhoaDangChon();

            if (id == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khoa này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua == DialogResult.Yes)
            {
                try
                {
                    khoaBLL.Xoa(id.Value);

                    MessageBox.Show("Xóa khoa thành công!");

                    TaiDanhSachKhoa();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi xóa khoa");
                }
            }
        }

        // 7. Nút Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDanhSachKhoa();
        }

        // 8. Nút Đóng
        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
