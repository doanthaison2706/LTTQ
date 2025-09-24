using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Bo_Sung
{
    internal class Car : IVehicle
    {
        private int fuel;
        public Car(int initialFuel)
        {
            fuel = initialFuel;
        }
        public void Drive()
        {
            if (fuel > 0)
            {
                Console.WriteLine("Xe đang di chuyển...");
                fuel -= 3;

                if (fuel < 0) fuel = 0;
            }
            else
            {
                Console.WriteLine("Xe hết xăng! Không thể di chuyển.");
            }
        }
        public bool Refuel(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Lượng xăng nhập không hợp lệ.");
                return false;
            }
            fuel += amount;
            Console.WriteLine($"Đã đổ thêm {amount} lít xăng. Nhiên liệu hiện tại: {fuel}");
            return true;
        }
        public int GetFuel()
        {
            return fuel;
        }
    }
}
