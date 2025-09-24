using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai_TH_3
{
    public partial class Form1 : Form
    {

        private bool KiemTraHopLe(TextBox txt, out double value)
        {
            if (double.TryParse(txt.Text, out value)) return true;
            MessageBox.Show($"Giá trị trong ô {txt.Name} không hợp lệ!",
                "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txt.Focus();
            return false;
        }

        private void btnGiai_Click(object sender, EventArgs e)
        {
            double a, b, c;

            if (!KiemTraHopLe(txtA, out a)) return;
            if (!KiemTraHopLe(txtB, out b)) return;
            if (!KiemTraHopLe(txtC, out c)) return;

            if (a == 0)
            {
                if (b == 0)
                    txtKetQua.Text = (c == 0) ? "Vô số nghiệm" : "Vô nghiệm";
                else
                    txtKetQua.Text = $"Nghiệm: x = {-c / b:0.00}";
            }
            else
            {
                double delta = b * b - 4 * a * c;
                if (delta < 0)
                    txtKetQua.Text = "Vô nghiệm thực";
                else if (delta == 0)
                    txtKetQua.Text = $"Nghiệm kép: x = {-b / (2 * a):0.00}";
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    txtKetQua.Text = $"x1 = {x1:0.00}, x2 = {x2:0.00}";
                }
            }
        }

        private void btnLamLai_Click(object sender, EventArgs e)
        {
            txtA.Text = "";
            txtB.Text = "";
            txtC.Text = "";
            txtKetQua.Text = "";
            txtA.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có muốn thoát không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes) this.Close();
        }
    }
}
