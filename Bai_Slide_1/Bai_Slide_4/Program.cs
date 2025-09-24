using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhập số phần tử của mảng: ");
            int n = int.Parse(Console.ReadLine());

            Mang1Chieu arr = new Mang1Chieu(n);

            Console.WriteLine("\nNhập mảng:");
            arr.Nhap();

            Console.WriteLine("\nMảng vừa nhập:");
            arr.Xuat();

            // Sắp xếp tăng dần
            arr.sapxep(0);
            Console.WriteLine("\nMảng sau khi sắp xếp tăng dần:");
            arr.Xuat();

            // Sắp xếp giảm dần
            arr.sapxep(1);
            Console.WriteLine("\nMảng sau khi sắp xếp giảm dần:");
            arr.Xuat();

            // Tìm kiếm
            Console.Write("\nNhập số cần tìm: ");
            int m = int.Parse(Console.ReadLine());
            int kq = arr.timkiem(m);

            if (kq == -1)
                Console.WriteLine($"Không tìm thấy {m} trong mảng.");
            else
                Console.WriteLine($"Tìm thấy {m} tại vị trí a[{kq}].");
        }
    }
}
