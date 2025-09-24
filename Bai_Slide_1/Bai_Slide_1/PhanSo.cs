using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_Slide_1
{
    internal class PhanSo
    {
        private int TuSo;  
        private int MauSo;  
        public PhanSo()
        {
            TuSo = 0;
            MauSo = 1;
        }
        public PhanSo(int tu, int mau)
        {
            if (mau == 0)
            {
                throw new ArgumentException("Mẫu số không thể bằng 0.");
            }
            TuSo = tu;
            MauSo = mau;
            RutGon();
        }
        public void Nhap()
        {
            Console.Write("Nhập tử số: ");
            TuSo = int.Parse(Console.ReadLine());

            Console.Write("Nhập mẫu số: ");
            MauSo = int.Parse(Console.ReadLine());

            if (MauSo == 0)
            {
                throw new ArgumentException("Mẫu số không thể bằng 0.");
            }

            RutGon();
        }
        public void Xuat()
        {
            if (MauSo == 1)
                Console.WriteLine($"{TuSo}");
            else
                Console.WriteLine($"{TuSo}/{MauSo}");
        }
        private void RutGon()
        {
            int ucln = UCLN(Math.Abs(TuSo), Math.Abs(MauSo));
            TuSo /= ucln;
            MauSo /= ucln;
            if (MauSo < 0)
            {
                TuSo = -TuSo;
                MauSo = -MauSo;
            }
        }
        private int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = a % b;
                a = b;
                b = temp;
            }
            return a;
        }
        public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.TuSo * b.MauSo + b.TuSo * a.MauSo,
                              a.MauSo * b.MauSo);
        }
        public static PhanSo operator -(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.TuSo * b.MauSo - b.TuSo * a.MauSo,
                              a.MauSo * b.MauSo);
        }
        public static PhanSo operator *(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.TuSo * b.TuSo, a.MauSo * b.MauSo);
        }
        public static PhanSo operator /(PhanSo a, PhanSo b)
        {
            if (b.TuSo == 0)
                throw new DivideByZeroException("Không thể chia cho 0.");
            return new PhanSo(a.TuSo * b.MauSo, a.MauSo * b.TuSo);
        }
    }
}
