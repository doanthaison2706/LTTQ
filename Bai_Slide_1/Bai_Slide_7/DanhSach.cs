using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_7
{
    internal class DanhSach
    {
        private int n;
        private SinhVien[] ds;

        public void NhapDanhSach()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Số lượng sinh viên phải > 0. Nhập lại: ");
            }

            ds = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập sinh viên thứ {i + 1} ---");
                ds[i] = new SinhVien();
                ds[i].Nhap();
            }
        }

        public void XuatDanhSach()
        {
            Console.WriteLine("\n--- Danh sách sinh viên ---");
            Console.WriteLine($"{"Mã SV",-10} {"Họ tên",-20} {"Năm sinh",-6} {"Quê quán",-15} {"Lập Trình",-6} {"CSDL",-6} {"TB",-6}");
            foreach (var sv in ds)
            {
                sv.Xuat();
            }
        }

        public void LietKeSinhVienGioi()
        {
            Console.WriteLine("\n--- Danh sách sinh viên có điểm TB > 8.0 ---");
            foreach (var sv in ds)
            {
                if (sv.DiemTB > 8.0)
                {
                    sv.Xuat();
                }
            }
        }

        public void SapXepTheoMaSV()
        {
            Array.Sort(ds, (sv1, sv2) => sv1.MaSV.CompareTo(sv2.MaSV));
        }
    }
}
