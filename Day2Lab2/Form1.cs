using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day2Lab2
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, double> priceMap = new Dictionary<string, double>()
        {
            {"Coca cola", 0.5},
            {"Pepsi", 0.8},
            {"Seven up", 1.0}
        };

        private readonly List<Order> orders = new List<Order>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // ComboBox đồ uống
            cboDoUong.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (var k in priceMap.Keys) cboDoUong.Items.Add(k);

            // ComboBox số lượng
            cboSoLuong.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int i = 1; i <= 10; i++) cboSoLuong.Items.Add(i);

            // readonly
            txtGiaThuyen.ReadOnly = true;
            txtTien.ReadOnly = true;

            // shortcuts
            btnThem.Text = "Thêm vào &DS"; // Alt+D
            btnThemMoi.Text = "Thêm &Mới"; // Alt+M
            btnThoat.Text = "T&hoát"; // Alt+H

        }

        private void rdoCaNgay_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoCaNgay.Checked) txtGiaThuyen.Text = "200";
        }

        private void rdoNuaNgay_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoNuaNgay.Checked) txtGiaThuyen.Text = "100";
        }

        //private void cboDoUong_SelectedIndexChanged_1(object sender, EventArgs e)
        //{
        //    if (cboSoLuong.SelectedIndex != -1)
        //        RecalculateTien();
        //} 
        private void cboSoLuong_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboDoUong.SelectedIndex != -1)
                RecalculateTien();
        }

        // Hàm tính tiền
        private void RecalculateTien()
        {
            if (cboDoUong.SelectedIndex == -1 || cboSoLuong.SelectedIndex == -1)
            {
                txtTien.Text = "";
                return;
            }
            string drink = cboDoUong.SelectedItem.ToString();
            double donGia = priceMap[drink];
            int soLuong = int.Parse(cboSoLuong.SelectedItem.ToString());
            double tien = donGia * soLuong;
            // hiển thị 
            txtTien.Text = tien.ToString("0.##");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (!rdoCaNgay.Checked && !rdoNuaNgay.Checked)
            {
                MessageBox.Show("Vui lòng chọn thời gian thuê (Cả ngày / Nửa ngày).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboDoUong.SelectedIndex == -1 || cboSoLuong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn đồ uống và số lượng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // đọc giá và tiền
            double giaThuyen = double.TryParse(txtGiaThuyen.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out double g) ? g : 0;
            double tienDoUong = double.TryParse(txtTien.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out double t) ? t : 0;

            var order = new Order
            {
                HoTen = txtHoTen.Text.Trim(),
                CaHayNua = rdoCaNgay.Checked ? "Cả ngày" : "Nửa ngày",
                GiaThuyen = giaThuyen,
                DoUong = cboDoUong.SelectedItem.ToString(),
                SoLuong = int.Parse(cboSoLuong.SelectedItem.ToString()),
                TienDoUong = tienDoUong
            };

            orders.Add(order);
            lstKhachHang.Items.Add(order.ToString());
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            txtHoTen.Text = "";
            rdoCaNgay.Checked = false;
            rdoNuaNgay.Checked = false;
            txtGiaThuyen.Text = "";
            cboDoUong.SelectedIndex = -1;
            cboSoLuong.SelectedIndex = -1;
            txtTien.Text = "0";
            txtHoTen.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        private void cboDoUong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSoLuong.SelectedIndex != -1)
                RecalculateTien();
        }
    }
}
