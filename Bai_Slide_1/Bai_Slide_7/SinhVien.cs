using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_7
{
    internal class SinhVien
    {
        // Thuộc tính
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public int NamSinh { get; set; }
        public string QueQuan { get; set; }

        private double diemLapTrinh;
        public double DiemLapTrinh
        {
            get => diemLapTrinh;
            set
            {
                if (value < 0 || value > 10)
                    throw new ArgumentException("Điểm lập trình phải trong khoảng 0 - 10.");
                diemLapTrinh = value;
            }
        }

        private double diemCSDL;
        public double DiemCSDL
        {
            get => diemCSDL;
            set
            {
                if (value < 0 || value > 10)
                    throw new ArgumentException("Điểm CSDL phải trong khoảng 0 - 10.");
                diemCSDL = value;
            }
        }

        public double DiemTB => (DiemLapTrinh + DiemCSDL) / 2.0;

        // Hàm tạo không tham số
        public SinhVien()
        {
            MaSV = "";
            HoTen = "";
            NamSinh = 2000;
            QueQuan = "";
            DiemLapTrinh = 0;
            DiemCSDL = 0;
        }

        // Hàm tạo có tham số
        public SinhVien(string maSV, string hoTen, int namSinh, string queQuan, double diemLapTrinh, double diemCSDL)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                throw new ArgumentException("Mã sinh viên không được để trống.");
            if (namSinh < 1900 || namSinh > DateTime.Now.Year)
                throw new ArgumentException("Năm sinh không hợp lệ.");

            MaSV = maSV;
            HoTen = hoTen;
            NamSinh = namSinh;
            QueQuan = queQuan;
            DiemLapTrinh = diemLapTrinh;
            DiemCSDL = diemCSDL;
        }

        // Nhập thông tin sinh viên
        public void Nhap()
        {
            Console.Write("Nhập mã sinh viên: ");
            MaSV = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(MaSV))
            {
                Console.Write("Mã sinh viên không được trống. Nhập lại: ");
                MaSV = Console.ReadLine();
            }

            Console.Write("Nhập họ tên: ");
            HoTen = Console.ReadLine();

            Console.Write("Nhập năm sinh: ");
            while (!int.TryParse(Console.ReadLine(), out int ns) || ns < 1900 || ns > DateTime.Now.Year)
            {
                Console.Write("Năm sinh không hợp lệ. Nhập lại: ");
            }
            NamSinh = ns;

            Console.Write("Nhập quê quán: ");
            QueQuan = Console.ReadLine();

            Console.Write("Nhập điểm lập trình: ");
            while (!double.TryParse(Console.ReadLine(), out double dlt) || dlt < 0 || dlt > 10)
            {
                Console.Write("Điểm phải từ 0 - 10. Nhập lại: ");
            }
            DiemLapTrinh = dlt;

            Console.Write("Nhập điểm CSDL: ");
            while (!double.TryParse(Console.ReadLine(), out double dcsdl) || dcsdl < 0 || dcsdl > 10)
            {
                Console.Write("Điểm phải từ 0 - 10. Nhập lại: ");
            }
            DiemCSDL = dcsdl;
        }

        // In thông tin sinh viên
        public void Xuat()
        {
            Console.WriteLine($"{MaSV,-10} {HoTen,-20} {NamSinh,-6} {QueQuan,-15} {DiemLapTrinh,-6} {DiemCSDL,-6} {DiemTB,-6:F2}");
        }
    }
}
