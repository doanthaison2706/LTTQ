using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_TH_1
{
    class TuyenSinh : ThiSinh
    {
        public int KhuVuc;

        public new void Input()
        {
            base.Input();
            Console.Write("Khu vực (1-3): ");
            KhuVuc = int.Parse(Console.ReadLine());
        }

        public double TongDiemKV()
        {
            int diemKV = (KhuVuc == 2 ? 1 : (KhuVuc == 3 ? 2 : 0));
            return base.TongDiem() + diemKV;
        }

        public void Output()
        {
            Console.WriteLine($"{sBD,-10}{hoTen,-20}{m1,5}{m2,5}{m3,5} KV={KhuVuc}  Tổng={TongDiemKV()}");
        }
    }
}
