
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class KhoaBLL
    {
        private readonly KhoaDAL khoaDAL = new KhoaDAL();

        public List<Khoa> LayDanhSach()
        {
            return khoaDAL.LayDanhSach();
        }

        public Khoa? LayTheoId(int id)
        {
            return khoaDAL.LayTheoId(id);
        }

        private void ValidateDuLieu(
            string tenKhoa,
            int? namThanhLap,
            int? tongSoGiangVien)
        {
            if (string.IsNullOrWhiteSpace(tenKhoa))
            {
                throw new Exception("Tên khoa không được để trống.");
            }

            if (namThanhLap.HasValue)
            {
                if (namThanhLap.Value < 1900 ||
                    namThanhLap.Value > DateTime.Now.Year)
                {
                    throw new Exception(
                        "Năm thành lập phải từ 1900 đến năm hiện tại.");
                }
            }

            if (tongSoGiangVien.HasValue &&
                tongSoGiangVien.Value < 0)
            {
                throw new Exception(
                    "Tổng số giảng viên không được là số âm.");
            }
        }

        public void ThemMoi(
            string tenKhoa,
            int? namThanhLap,
            int? tongSoGiangVien)
        {
            ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);

            tenKhoa = tenKhoa.Trim();

            if (khoaDAL.KiemTraTrungTen(tenKhoa))
            {
                throw new Exception("Tên khoa đã tồn tại.");
            }

            Khoa khoa = new Khoa
            {
                TenKhoa = tenKhoa
            };

            khoaDAL.ThemMoi(khoa);
        }

        public void CapNhat(
            int id,
            string tenKhoa,
            int? namThanhLap,
            int? tongSoGiangVien)
        {
            ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);

            tenKhoa = tenKhoa.Trim();

            if (khoaDAL.KiemTraTrungTen(tenKhoa, id))
            {
                throw new Exception("Tên khoa đã tồn tại.");
            }

            Khoa khoa = new Khoa
            {
                Id = id,
                TenKhoa = tenKhoa
            };

            khoaDAL.CapNhat(khoa);
        }
        public void Xoa(int id)
        {
            int soSinhVien = khoaDAL.DemSoSinhVienThuocKhoa(id);

            if (soSinhVien > 0)
            {
                throw new Exception(
                    $"Không thể xóa khoa này vì đang có {soSinhVien} sinh viên thuộc khoa.");
            }

            khoaDAL.Xoa(id);
        }
    }
}
