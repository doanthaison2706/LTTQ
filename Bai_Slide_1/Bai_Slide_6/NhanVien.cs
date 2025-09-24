using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_6
{
    internal class NhanVien
    {
        private string hoTen;
        private int namSinh;
        private string diaChi;
        private double luongCoBan;
        private double heSo;
        private double phuCap;
        private double tongTien;
        public NhanVien()
        {
            hoTen = "";
            namSinh = 0;
            diaChi = "";
            luongCoBan = 0;
            heSo = 0;
            phuCap = 0;
            tongTien = 0;
        }
        public void Nhap()
        {
            Console.Write("Nhập họ tên: ");
            hoTen = Console.ReadLine();

            Console.Write("Nhập năm sinh: ");
            namSinh = int.Parse(Console.ReadLine());

            Console.Write("Nhập địa chỉ: ");
            diaChi = Console.ReadLine();

            Console.Write("Nhập lương cơ bản: ");
            luongCoBan = double.Parse(Console.ReadLine());

            Console.Write("Nhập hệ số: ");
            heSo = double.Parse(Console.ReadLine());

            Console.Write("Nhập phụ cấp: ");
            phuCap = double.Parse(Console.ReadLine());
        }
        public void TinhLuong()
        {
            tongTien = luongCoBan * heSo + phuCap;
        }
        public void Xuat()
        {
            Console.WriteLine("\n--- Thông tin nhân viên ---");
            Console.WriteLine("Họ tên: " + hoTen);
            Console.WriteLine("Năm sinh: " + namSinh);
            Console.WriteLine("Địa chỉ: " + diaChi);
            Console.WriteLine("Lương cơ bản: " + luongCoBan);
            Console.WriteLine("Hệ số: " + heSo);
            Console.WriteLine("Phụ cấp: " + phuCap);
            Console.WriteLine("Tổng tiền: " + tongTien);
        }
    }
}
