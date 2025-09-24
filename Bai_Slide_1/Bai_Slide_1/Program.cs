using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhập phân số thứ nhất:");
            PhanSo ps1 = new PhanSo();
            ps1.Nhap();

            Console.WriteLine("Nhập phân số thứ hai:");
            PhanSo ps2 = new PhanSo();
            ps2.Nhap();

            Console.WriteLine("\nPhân số thứ nhất: ");
            ps1.Xuat();

            Console.WriteLine("Phân số thứ hai: ");
            ps2.Xuat();

            Console.WriteLine("\nKết quả các phép toán:");
            Console.Write("Tổng: "); (ps1 + ps2).Xuat();
            Console.Write("Hiệu: "); (ps1 - ps2).Xuat();
            Console.Write("Tích: "); (ps1 * ps2).Xuat();
            Console.Write("Thương: "); (ps1 / ps2).Xuat();
        }
    }
}
