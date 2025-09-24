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

namespace Day2Lab
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, int> monToTC = new Dictionary<string, int>()
        {
            {"Tin học đại cương", 2},
            {"Giải tích F1", 3},
            {"Tiếng Anh A0", 3},
            {"Triết học Mác – Lênin", 2},
            {"Vật lý F1", 3}
        };

        // lưu dữ liệu thực tế
        private readonly List<MonHoc> dsMonHoc = new List<MonHoc>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Thiết lập combo
            cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonHoc.Items.AddRange(monToTC.Keys.ToArray());

            // read-only các textbox kết quả
            txtSoTinChi.ReadOnly = true;
            txtTongTC.ReadOnly = true;
            txtTongDiem.ReadOnly = true;
            txtDiemTB.ReadOnly = true;

            // set shortcuts (mnemonic) hiển thị trong Designer hoặc code
            btnThem.Text = "Thêm vào &DS"; // Alt+D
            btnTinh.Text = "&Tính"; // Alt+T
            //btnThemMoi.Text = "Thêm &Mới"; // Alt+M
            btnThoat.Text = "T&hoát"; // Alt+H
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cboMonHoc.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn môn học.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ten = cboMonHoc.SelectedItem.ToString();
            int tc = monToTC[ten];

            string diemRaw = txtDiem.Text.Trim();
            if (string.IsNullOrEmpty(diemRaw))
            {
                MessageBox.Show("Vui lòng nhập điểm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Diem.Focus();
                return;
            }

            // chuẩn hoá dấu phẩy -> chấm nếu người dùng nhập ','
            diemRaw = diemRaw.Replace(',', '.');

            if (!double.TryParse(diemRaw, System.Globalization.NumberStyles.Float,
                                 System.Globalization.CultureInfo.InvariantCulture,
                                 out double diem))
            {
                MessageBox.Show("Điểm phải là số hợp lệ (ví dụ 5.0 hoặc 6.3).",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiem.Focus();
                return;
            }

            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải nằm trong khoảng 0 - 10.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Diem.Focus();
                return;
            }

            // optional: tránh thêm môn trùng lặp (bạn có thể bỏ phần này nếu muốn cho phép thêm lần nữa)
            if (dsMonHoc.Any(x => x.Ten == ten))
            {
                var r = MessageBox.Show("Môn này đã có trong danh sách. Bạn có muốn ghi đè (OK) hay hủy (Cancel)?", "Trùng", MessageBoxButtons.OKCancel);
                if (r == DialogResult.Cancel) return;
                // nếu OK: xoá món cũ
                dsMonHoc.RemoveAll(x => x.Ten == ten);
            }

            dsMonHoc.Add(new MonHoc(ten, tc, diem));
            RefreshListBox();
            // reset input điểm
            txtDiem.Text = "";
            cboMonHoc.Focus();
        }
        // cập nhật ListBox hiển thị
        private void RefreshListBox()
        {
            lstDanhSach.Items.Clear();
            foreach (var m in dsMonHoc)
                lstDanhSach.Items.Add(m.ToString()); // đã format sẵn
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            if (dsMonHoc.Count == 0)
            {
                MessageBox.Show("Danh sách rỗng. Hãy thêm môn học trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int tongTC = dsMonHoc.Sum(x => x.TinChi);
            double tongDiem = dsMonHoc.Sum(x => x.Diem * x.TinChi); // tổng điểm theo tín chỉ
            double diemTB = tongDiem / tongTC;

            txtTongTC.Text = tongTC.ToString();
            txtTongDiem.Text = tongDiem.ToString("0.0");
            txtDiemTB.Text = diemTB.ToString("0.0");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        private void txtTongTC_Click(object sender, EventArgs e)
        {

        }

        private void txtSoTC_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMonHoc.SelectedIndex == -1) return;
            var ten = cboMonHoc.SelectedItem.ToString();
            txtSoTinChi.Text = monToTC[ten].ToString();
        }

        private void txtDiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;

            // cho phép phím điều khiển (Backspace, Delete, v.v.)
            if (char.IsControl(e.KeyChar))
                return;

            // chỉ cho phép số hoặc dấu '.' hoặc ','
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true; // chặn ký tự không hợp lệ
                return;
            }

            // chỉ cho phép 1 dấu thập phân ('.' hoặc ',')
            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                (tb.Text.Contains('.') || tb.Text.Contains(',')))
            {
                e.Handled = true; // chặn nếu đã có dấu thập phân rồi
            }
        }
    }
}
