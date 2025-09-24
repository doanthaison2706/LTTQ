using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai_TH_2
{
    public partial class Form1 : Form
    {

        private bool KiemTraHopLe(TextBox txt, out double value)
        {
            if (double.TryParse(txt.Text, out value))
                return true;
            MessageBox.Show($"Giá trị \"{txt.Name}\" không hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txt.Focus();
            return false;
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            double x1, y1, x2, y2;

            if (!KiemTraHopLe(txtX1, out x1)) return;
            if (!KiemTraHopLe(txtY1, out y1)) return;
            if (!KiemTraHopLe(txtX2, out x2)) return;
            if (!KiemTraHopLe(txtY2, out y2)) return;

            // hệ số góc
            if (x2 == x1)
            {
                txtHeSoGoc.Text = "∞ (đường thẳng đứng)";
            }
            else
            {
                double m = (y2 - y1) / (x2 - x1);
                txtHeSoGoc.Text = m.ToString("0.00");
            }

            // khoảng cách
            double kc = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
            txtKhoangCach.Text = kc.ToString("0.00");
        }

        private void btnLamLai_Click(object sender, EventArgs e)
        {
            txtX1.Text = "";
            txtY1.Text = "";
            txtX2.Text = "";
            txtY2.Text = "";
            txtHeSoGoc.Text = "";
            txtKhoangCach.Text = "";
            txtX1.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
