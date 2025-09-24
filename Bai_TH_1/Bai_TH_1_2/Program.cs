using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_TH_1_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            while (true)
            {
                Console.Write("Nhập số hợp đồng thuê xe: ");
                if (int.TryParse(Console.ReadLine(), out n) && n > 0) break;
                Console.WriteLine("Nhập số nguyên > 0!");
            }

            Xe[] ds = new Xe[n];
            for (int i = 0; i < n; i++)
            {
                int loai;
                while (true)
                {
                    Console.Write("Loại xe (1=Du lịch, 2=Tải): ");
                    if (int.TryParse(Console.ReadLine(), out loai) && (loai == 1 || loai == 2)) break;
                    Console.WriteLine("Chỉ được nhập 1 hoặc 2!");
                }

                if (loai == 1) ds[i] = new XeDuLich();
                else ds[i] = new XeTai();

                ds[i].Nhap();
            }

            Console.WriteLine("\nDanh sách thuê xe:");
            foreach (var xe in ds) xe.Xuat();
        }
    }
}
