using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BT_OOP_1
{
    internal class LopSinhVien
    {
        int n;
        SinhVien[] sv;
        public void NhapDS()
        {
            Console.Write("Nhap so sinh vien: ");
            n = int.Parse(Console.ReadLine());
            sv = new SinhVien[n];
            for (int i = 0; i < n; i++) {
                Console.WriteLine("Nhap thong tin sinh vien thu" + (i + 1) + ": ");
                sv[i] = new SinhVien();
                sv[i].Input();
            }
        }
        public int countCDDA() {
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (sv[i].checkCDDA())
                {
                    count++;
                }
            }
            return count;
        }

        public int countNL()
        {
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (sv[i].checkNL())
                {
                    count++;
                }
            }
            return count;
        }
    }
    
}
