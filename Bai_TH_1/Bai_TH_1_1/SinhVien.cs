using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_TH_1_1
{
    internal class SinhVien
    {
        public string HoTen;
        public DateTime NgaySinh;
        public double LT, CSDL, TKWeb;

        private double NhapDiem(string mon)
        {
            double diem;
            while (true)
            {
                Console.Write($"Điểm {mon}: ");
                if (double.TryParse(Console.ReadLine(), out diem) && diem >= 0 && diem <= 10)
                    return diem;
                Console.WriteLine("Điểm không hợp lệ, nhập lại (0-10)!");
            }
        }

        public void Nhap()
        {
            Console.Write("Họ tên: ");
            HoTen = Console.ReadLine();

            while (true)
            {
                Console.Write("Ngày sinh (dd/MM/yyyy): ");
                if (DateTime.TryParse(Console.ReadLine(), out DateTime ns))
                {
                    NgaySinh = ns;
                    break;
                }
                Console.WriteLine("Ngày sinh không hợp lệ!");
            }

            LT = NhapDiem("Lập trình");
            CSDL = NhapDiem("CSDL");
            TKWeb = NhapDiem("Thiết kế web");
        }

        public double DTB() => (LT + CSDL + TKWeb) / 3;
        public bool KhongMonNaoDuoi5() => LT >= 5 && CSDL >= 5 && TKWeb >= 5;
    }
}
