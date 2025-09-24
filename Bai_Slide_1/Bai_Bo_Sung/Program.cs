using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Bo_Sung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car myCar = new Car(0);
            Console.Write("Nhập lượng xăng cần đổ: ");
            int amount = int.Parse(Console.ReadLine());
            myCar.Refuel(amount);

            Console.WriteLine("\nBắt đầu lái xe...\n");
            while (myCar.GetFuel() > 0)
            {
                myCar.Drive();
                Console.WriteLine($"Nhiên liệu còn lại: {myCar.GetFuel()}");
            }
            Console.WriteLine("\nChuyến đi kết thúc. Xe đã hết xăng!");
        }
    }
}
