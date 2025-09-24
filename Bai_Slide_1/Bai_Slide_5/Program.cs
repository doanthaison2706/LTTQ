using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhập số dòng: ");
            int m = int.Parse(Console.ReadLine());

            Console.Write("Nhập số cột: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("\nNhập ma trận A:");
            MaTran A = new MaTran(m, n);
            A.Nhap();

            Console.WriteLine("\nNhập ma trận B:");
            MaTran B = new MaTran(m, n);
            B.Nhap();

            Console.WriteLine("\nMa trận A:");
            A.Xuat();

            Console.WriteLine("\nMa trận B:");
            B.Xuat();

            Console.WriteLine("\nA + B:");
            A.Cong(B).Xuat();

            Console.WriteLine("\nA - B:");
            A.Hieu(B).Xuat();

            try
            {
                Console.WriteLine("\nA × B:");
                A.Tich(B).Xuat();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Không thể nhân A × B: " + ex.Message);
            }

            Console.WriteLine("\nChuyển vị của A:");
            A.ChuyenVi().Xuat();

            Console.WriteLine("\nA có phải ma trận vuông? " + (A.LaMaTranVuong() ? "Có" : "Không"));
        }
    }
}
