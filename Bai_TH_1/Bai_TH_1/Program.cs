using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_TH_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhập số thí sinh: ");
            int n = int.Parse(Console.ReadLine());
            TuyenSinh[] ds = new TuyenSinh[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nThí sinh {i + 1}:");
                ds[i] = new TuyenSinh();
                ds[i].Input();
            }

            Console.Write("Nhập điểm chuẩn: ");
            double diemChuan = double.Parse(Console.ReadLine());

            Console.WriteLine("\nDanh sách trúng tuyển:");
            foreach (var ts in ds)
                if (ts.TongDiemKV() >= diemChuan) ts.Output();
        }
    }
}
