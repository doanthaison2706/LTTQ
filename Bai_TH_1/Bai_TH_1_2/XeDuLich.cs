using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_TH_1_2
{
    internal class XeDuLich : Xe
    {
        public override double TinhTien()
        {
            if (SoGio <= 0) return 0;
            return 250000 + (SoGio - 1) * 70000;
        }
    }
}
