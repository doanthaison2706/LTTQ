using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_TH_1_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhập số SV: ");
            int n = int.Parse(Console.ReadLine());
            SinhVien[] ds = new SinhVien[n];

            for (int i = 0; i < n; i++)
            {
                ds[i] = new SinhVien();
                Console.WriteLine($"\nSV {i + 1}:");
                ds[i].Nhap();
            }

            int soKL = ds.Count(sv => sv.DTB() >= 8 && sv.KhongMonNaoDuoi5());
            int soCD = ds.Count(sv => sv.KhongMonNaoDuoi5());

            Console.WriteLine($"\nSố SV làm khóa luận: {soKL}");
            Console.WriteLine($"Số SV làm chuyên đề: {soCD}");
        }
    }
}
