using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_OOP_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LopSinhVien cntt2 = new LopSinhVien();
            cntt2.NhapDS();
            Console.WriteLine("So luong sinh vien đc lam chuyen de do an: " + cntt2.countCDDA());
            Console.WriteLine("So luon sinh vien dc lam khoa luan tot nghiep: " + cntt2.countNL());
        }

    }
}
