using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Lab2
{
    internal class Order
    {
        public string HoTen { get; set; }
        public string CaHayNua { get; set; } // "Cả ngày" / "Nửa ngày"
        public double GiaThuyen { get; set; }
        public string DoUong { get; set; }
        public int SoLuong { get; set; }
        public double TienDoUong { get; set; }

        public override string ToString()
        {
            // format: Họ tên | Cả ngày | DoUong xSL | Giá thuyền | Tiền đồ uống
            return $"{HoTen} | {CaHayNua} | {DoUong} x{SoLuong} | Giá thuyền: {GiaThuyen:0.##} | Tiền đồ uống: {TienDoUong:0.##}";
        }
    }
}
