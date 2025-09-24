using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_4
{
    internal class Mang1Chieu
    {
        private int n;   
        private int[] a;  
        public Mang1Chieu(int n)
        {
            this.n = n;
            a = new int[n];
        }
        public void Nhap()
        {
            for (int i = 0; i < n; i++)
            {
                Console.Write($"a[{i}] = ");
                a[i] = int.Parse(Console.ReadLine());
            }
        }
        public void Xuat()
        {
            Console.WriteLine("Mảng hiện tại:");
            for (int i = 0; i < n; i++)
            {
                Console.Write(a[i] + " ");
            }
            Console.WriteLine();
        }
        public void sapxep(int thutu)
        {
            Array.Sort(a);
            if (thutu == 1) 
            {
                Array.Reverse(a);
            }
        }
        public int timkiem(int m)
        {
            for (int i = 0; i < n; i++)
            {
                if (a[i] == m)
                    return i;
            }
            return -1; 
        }
    }
}
