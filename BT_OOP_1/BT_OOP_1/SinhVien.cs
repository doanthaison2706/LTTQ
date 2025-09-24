using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_OOP_1
{
    internal class SinhVien
    {
        string HoTen;
        DateTime NamSinh;
        float lt, csdl, lTWeb;
        public void Input()
        {
            Console.Write("Ho ten:");
            HoTen = Console.ReadLine();
            Console.Write("Nam sinh: ");
            NamSinh = DateTime.Parse(Console.ReadLine());
            Console.Write("Diem lap trinh: ");
            lt = float.Parse(Console.ReadLine());
            Console.Write("Diem co so du lieu: ");
            csdl = float.Parse(Console.ReadLine());
            Console.Write("Diem thiet ke web: ");
            lTWeb = float.Parse(Console.ReadLine());
        }

        public void Output() { 
            Console.WriteLine(HoTen + "\t" + NamSinh + "\t" + lt + "\t" + csdl + "\t" + lTWeb);
        }
        float diemTB()
        {
            return (lt + csdl + lTWeb) / 3;
        }
        public bool checkCDDA()
        {
            bool check = false;
            if (lt >= 5 && csdl >= 5 && lTWeb >= 5 && diemTB() >= 8)
            {
                check = true;
            }
            return check;
        }

        public bool checkNL()
        {
            bool check = false;
            if (lt >= 5 && csdl >= 5 && lTWeb >= 5)
            {
                check = true;
            }
            return check;
        }
    }
}
