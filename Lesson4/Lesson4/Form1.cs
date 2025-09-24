using System;
using System.Drawing;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Lesson4
{
    public partial class Form : System.Windows.Forms.Form
    {
        public Form()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.LightPink;

            // Thêm dữ liệu mẫu cho ListBox danh sách hàng
            listBoxDanhSach.Items.AddRange(new string[]
            {
                "Sữa tươi",
                "Bánh mì",
                "Trà xanh",
                "Cà phê",
                "Kẹo socola"
            });
        }

        // Double click để thêm hàng vào danh sách đặt mua
        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            string item = listBoxDanhSach.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(item)) return;

            if (listBoxDatMua.Items.Contains(item))
            {
                MessageBox.Show("Đơn hàng đã được thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                listBoxDatMua.Items.Add(item);
            }
        }

        // Double click để xóa hàng khỏi danh sách đặt mua
        private void listBoxDatMua_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxDatMua.SelectedItem == null) return;

            string itemToDelete = listBoxDatMua.SelectedItem.ToString();
            DialogResult dr = MessageBox.Show($"Bạn có muốn xóa {itemToDelete} không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                listBoxDatMua.Items.Remove(itemToDelete);
            }
        }

        // Nút Đồng ý (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Họ tên
            if (string.IsNullOrWhiteSpace(Name.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Name.Focus();
                return;
            }

            // 2. Số điện thoại
            string phone = Phone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Phone.Focus();
                return;
            }

            // Regex cơ bản cho số điện thoại VN
            if (!Regex.IsMatch(phone, @"^(0|\+84)[0-9]{9,10}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Phone.Focus();
                return;
            }

            // 3. Danh sách hàng
            if (listBoxDatMua.Items.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một mặt hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Phương thức thanh toán
            string phuongThuc = "";
            if (Money.Checked) phuongThuc = "Tiền mặt";
            else if (Sec.Checked) phuongThuc = "Séc";
            else if (Card.Checked) phuongThuc = "Thẻ tín dụng";

            if (string.IsNullOrEmpty(phuongThuc))
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5. Hình thức liên lạc
            string lienlac = "";
            if (checkPhone.Checked) lienlac += "Điện thoại ";
            if (checkFax.Checked) lienlac += "Fax ";
            if (checkEmail.Checked) lienlac += "Email ";

            if (string.IsNullOrEmpty(lienlac))
            {
                MessageBox.Show("Vui lòng chọn ít nhất một hình thức liên lạc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 6. Danh sách hàng
            string dsHang = "";
            foreach (var item in listBoxDatMua.Items)
            {
                dsHang += "- " + item.ToString() + "\n";
            }

            // Hiển thị thông tin đơn hàng
            MessageBox.Show(
                $"Khách hàng: {Name.Text}\n" +
                $"SĐT: {phone}\n" +
                $"Thanh toán: {phuongThuc}\n" +
                $"Liên lạc: {lienlac}\n" +
                $"Danh sách hàng:\n{dsHang}",
                "Thông tin đơn hàng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Nút Thoát (button3)
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // TextBox Họ tên: chỉ cho nhập chữ
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // TextBox SĐT: chỉ cho nhập số và dấu +
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+')
            {
                e.Handled = true;
            }
        }
    }
}
