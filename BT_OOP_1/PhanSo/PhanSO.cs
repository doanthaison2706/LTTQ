using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhanSo
{
    internal class PhanSO
    {
        int ts, ms;
        public PhanSO(int ts, int ms)
        {
            this.ts = ts;
            this.ms = ms;
        }
        int UCLN(int ts, int ms)
        {
            int uc = 1;
            while (ts != ms)
            {
                if (ts > ms)
                {
                    ts = ts - ms;
                }
                if (ts < ms)
                {
                    ms = ms - ts;
                }
            }
        }
        public void RutGon(int ts, int ms)
        {
            ts = ts / UCLN(ts, ms);
            ms = ms / UCLN(ts, ms);
        }

        public static PhanSO operator+(PhanSO a, PhanSO b)
        {
            PhanSO c;
            c.ts = a.ts * b.ms + b.ts * a.ms;
            c.ms = a.ms * b.ms;
            c.RutGon(c.ts, c.ms);


        }
    }
}
