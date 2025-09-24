using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_5
{
    internal class MaTran
    {
        private int m;       
        private int n;      
        private int[,] a;    
        public MaTran(int m, int n)
        {
            this.m = m;
            this.n = n;
            a = new int[m, n];
        }
        public void Nhap()
        {
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }
        public void Xuat()
        {
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(a[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        public MaTran Cong(MaTran other)
        {
            if (this.m != other.m || this.n != other.n)
                throw new ArgumentException("Hai ma trận không cùng kích thước, không thể cộng.");

            MaTran result = new MaTran(m, n);

            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    result.a[i, j] = this.a[i, j] + other.a[i, j];

            return result;
        }
        public MaTran Hieu(MaTran other)
        {
            if (this.m != other.m || this.n != other.n)
                throw new ArgumentException("Hai ma trận không cùng kích thước, không thể trừ.");

            MaTran result = new MaTran(m, n);

            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    result.a[i, j] = this.a[i, j] - other.a[i, j];

            return result;
        }
        public MaTran Tich(MaTran other)
        {
            if (this.n != other.m)
                throw new ArgumentException("Số cột ma trận A phải bằng số dòng ma trận B.");

            MaTran result = new MaTran(this.m, other.n);

            for (int i = 0; i < this.m; i++)
            {
                for (int j = 0; j < other.n; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < this.n; k++)
                    {
                        sum += this.a[i, k] * other.a[k, j];
                    }
                    result.a[i, j] = sum;
                }
            }
            return result;
        }
        public MaTran ChuyenVi()
        {
            MaTran result = new MaTran(n, m);

            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    result.a[j, i] = this.a[i, j];

            return result;
        }
        public bool LaMaTranVuong()
        {
            return m == n;
        }
    }
}
