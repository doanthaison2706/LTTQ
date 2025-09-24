using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Nhập điểm A
            Console.WriteLine("Nhập tọa độ điểm A:");
            Diem2D A = new Diem2D();
            A.Nhap();

            // Nhập điểm B
            Console.WriteLine("\nNhập tọa độ điểm B:");
            Diem2D B = new Diem2D();
            B.Nhap();

            // In tọa độ
            Console.Write("\nTọa độ điểm A: ");
            A.Xuat();

            Console.Write("Tọa độ điểm B: ");
            B.Xuat();

            // Tính khoảng cách
            double d = A.KhoangCach(B);
            Console.WriteLine($"\nKhoảng cách giữa A và B: {d}");
        }
    }
}
