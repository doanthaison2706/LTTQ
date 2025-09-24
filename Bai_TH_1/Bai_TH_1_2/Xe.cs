using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_TH_1_2
{
    abstract class Xe
    {
        public string HoTen;
        public int SoGio;

        public virtual void Nhap()
        {
            Console.Write("Họ tên: ");
            HoTen = Console.ReadLine();

            while (true)
            {
                Console.Write("Số giờ thuê: ");
                if (int.TryParse(Console.ReadLine(), out int gio) && gio > 0)
                {
                    SoGio = gio;
                    break;
                }
                Console.WriteLine("Số giờ phải > 0!");
            }
        }

        public abstract double TinhTien();

        public virtual void Xuat()
        {
            Console.WriteLine($"{HoTen,-20} {SoGio,5} giờ  Thành tiền={TinhTien():N0} VND");
        }
    }
}
