using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DanhSach danhSach = new DanhSach();
            danhSach.NhapDanhSach();
            danhSach.XuatDanhSach();

            danhSach.LietKeSinhVienGioi();

            danhSach.SapXepTheoMaSV();
            Console.WriteLine("\n--- Danh sách sau khi sắp xếp theo Mã SV ---");
            danhSach.XuatDanhSach();

            Console.ReadKey();
        }
    }
}
