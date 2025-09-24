using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Lab
{
    internal class MonHoc
    {
        public string Ten { get; set; }
        public int TinChi { get; set; }
        public double Diem { get; set; }

        public MonHoc(string ten, int tc, double diem)
        {
            Ten = ten;
            TinChi = tc;
            Diem = diem;
        }

        public override string ToString()
        {
            // hiển thị theo "Tên | TC | Điểm" và điểm format 1 chữ số thập phân
            return $"{Ten} | {TinChi} | {Diem:0.0}";
        }
    }
}
