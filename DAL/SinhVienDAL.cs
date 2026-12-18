
using Microsoft.EntityFrameworkCore;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class SinhVienDAL
    {
        public List<SinhVien> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();

            return db.SinhViens
                .Include(sv => sv.Khoa)
                .OrderBy(sv => sv.MaSV)
                .ToList();
        }

        public SinhVien? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            return db.SinhViens
                .Include(sv => sv.Khoa)
                .FirstOrDefault(sv => sv.Id == id);
        }

        public bool KiemTraTrungMa(string maSV)
        {
            using var db = new QuanLySinhVienDbContext();

            return db.SinhViens.Any(sv => sv.MaSV == maSV);
        }

        public void ThemMoi(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();

            db.SinhViens.Add(sv);
            db.SaveChanges();
        }

        public void CapNhat(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();

            SinhVien? svTrongDb = db.SinhViens
                .FirstOrDefault(s => s.Id == sv.Id);

            if (svTrongDb == null)
            {
                throw new Exception("Không tìm thấy sinh viên cần cập nhật.");
            }

            svTrongDb.HoTen = sv.HoTen;
            svTrongDb.NgaySinh = sv.NgaySinh;
            svTrongDb.GioiTinh = sv.GioiTinh;
            svTrongDb.DiemTB = sv.DiemTB;
            svTrongDb.KhoaId = sv.KhoaId;

            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            SinhVien? sv = db.SinhViens
                .FirstOrDefault(s => s.Id == id);

            if (sv == null)
            {
                throw new Exception("Không tìm thấy sinh viên cần xóa.");
            }

            db.SinhViens.Remove(sv);
            db.SaveChanges();
        }

        public List<SinhVien> TimKiem(
            string? tuKhoaVanBan,
            int? khoaId,
            double diemTu,
            double diemDen,
            bool baoGomChuaCoDiem)
        {
            using var db = new QuanLySinhVienDbContext();

            var truyVan = db.SinhViens
                .Include(sv => sv.Khoa)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoaVanBan))
            {
                string tuKhoa = tuKhoaVanBan.Trim().ToLower();

                truyVan = truyVan.Where(sv =>
                    sv.MaSV.ToLower().Contains(tuKhoa) ||
                    sv.HoTen.ToLower().Contains(tuKhoa));
            }

            if (khoaId.HasValue)
            {
                truyVan = truyVan.Where(sv =>
                    sv.KhoaId == khoaId.Value);
            }

            var danhSach = truyVan.ToList();

            danhSach = danhSach
                .Where(sv =>
                    (sv.DiemTB.HasValue &&
                     sv.DiemTB.Value >= diemTu &&
                     sv.DiemTB.Value <= diemDen)
                    ||
                    (!sv.DiemTB.HasValue && baoGomChuaCoDiem))
                .OrderBy(sv => sv.MaSV)
                .ToList();

            return danhSach;
        }
    }
}
