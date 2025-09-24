using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_TH_1
{
    internal class ThiSinh
    {
        public string sBD, hoTen;
        public double m1, m2, m3;

        public void Input()
        {
            Console.Write("SBD: ");
            sBD = Console.ReadLine();
            Console.Write("Họ tên: ");
            hoTen = Console.ReadLine();
            Console.Write("Điểm môn thứ nhất: ");
            m1 = double.Parse(Console.ReadLine());
            Console.Write("Điểm môn thứ hai: ");
            m2 = double.Parse(Console.ReadLine());
            Console.Write("Điểm môn thứ ba: ");
            m3 = double.Parse(Console.ReadLine());
        }

        public double TongDiem()
        {
            return m1 + m2 + m3;
        }
    }
}
