using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_3
{
    internal class Diem2D
    {
        private double x; 
        private double y; 
        public Diem2D()
        {
            x = 0;
            y = 0;
        }
        public Diem2D(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        // Nhập tọa độ
        public void Nhap()
        {
            Console.Write("Nhập hoành độ x: ");
            x = double.Parse(Console.ReadLine());

            Console.Write("Nhập tung độ y: ");
            y = double.Parse(Console.ReadLine());
        }

        // In tọa độ
        public void Xuat()
        {
            Console.WriteLine($"({x}, {y})");
        }

        // Tính khoảng cách giữa 2 điểm
        public double KhoangCach(Diem2D other)
        {
            double dx = this.x - other.x;
            double dy = this.y - other.y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
