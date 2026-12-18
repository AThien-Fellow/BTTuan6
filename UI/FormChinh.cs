using BLL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{

    public partial class FormChinh : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        public FormChinh()
        {
            InitializeComponent();
            TaiDanhSachKhoa();
        }
        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();

            dtpNgaySinh.Value = DateTime.Now;

            cboGioiTinh.SelectedIndex = -1;
            cboKhoa.SelectedIndex = -1;

            txtMaSV.Enabled = true;

            dgvSinhVien.CurrentCell = null;
        }

        private void TaiDanhSachSinhVien()
        {
            try
            {
                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = sinhVienBLL.LayDanhSach();

                foreach (string column in new[] { "Id", "KhoaId", "Khoa" })
                {
                    if (dgvSinhVien.Columns.Contains(column))
                        dgvSinhVien.Columns[column].Visible = false;
                }

                dgvSinhVien.Columns["MaSV"].HeaderText = "Mã sinh viên";
                dgvSinhVien.Columns["HoTen"].HeaderText = "Họ tên";
                dgvSinhVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dgvSinhVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                dgvSinhVien.Columns["DiemTB"].HeaderText = "Điểm TB";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách sinh viên: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void TaiDanhSachKhoa()
        {
            cboKhoa.DataSource = khoaBLL.LayDanhSach();
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                sinhVienBLL.ThemMoi(
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    cboGioiTinh.Text,
                    cboKhoa.SelectedValue == null
                        ? 0
                        : Convert.ToInt32(cboKhoa.SelectedValue),
                    txtDiemTB.Text
                );

                MessageBox.Show(
                    "Thêm sinh viên thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LamMoiForm();
                TaiDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Không thể thêm sinh viên",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            try
            {
                int id = Convert.ToInt32(
                    dgvSinhVien.CurrentRow.Cells["Id"].Value
                );

                sinhVienBLL.CapNhat(
                    id,
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    cboGioiTinh.Text,
                    Convert.ToInt32(cboKhoa.SelectedValue),
                    txtDiemTB.Text
                );

                MessageBox.Show("Cập nhật sinh viên thành công!");

                LamMoi();
                TaiDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(
                        dgvSinhVien.CurrentRow.Cells["Id"].Value
                    );

                    sinhVienBLL.Xoa(id);

                    MessageBox.Show("Xóa sinh viên thành công!");

                    LamMoi();
                    TaiDanhSachSinhVien();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Thông báo");
                }
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];

            txtMaSV.Text = row.Cells["MaSV"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();

            dtpNgaySinh.Value = Convert.ToDateTime(
                row.Cells["NgaySinh"].Value
            );

            cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();

            cboKhoa.SelectedValue = Convert.ToInt32(
                row.Cells["KhoaId"].Value
            );

            txtDiemTB.Text = row.Cells["DiemTB"].Value?.ToString();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();

            if (cboGioiTinh.Items.Count > 0)
                cboGioiTinh.SelectedIndex = 0;

            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;

            dtpNgaySinh.Value = DateTime.Now;

            dgvSinhVien.ClearSelection();
        }

        private void btnQuanLyKhoa_Click(object sender, EventArgs e)
        {
            using (FormQuanLyKhoa_ form = new FormQuanLyKhoa_())
            {
                form.ShowDialog();
            }

            TaiDanhSachKhoa();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            FormTimKiemSinhVien formTimKiemSinhVien = new FormTimKiemSinhVien();
            formTimKiemSinhVien.Show();
        }
    }
}
