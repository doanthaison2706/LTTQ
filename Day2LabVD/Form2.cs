using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Day2LabVD
{
    public partial class Form2 : Form
    {
        private List<NguoiGui> listNguoiGuis;

        public Form2()
        {
            InitializeComponent();
            // Lấy danh sách từ StaticData
            listNguoiGuis = StaticData._NguoiGui;
        }

        //private void btnTim_Click(object sender, EventArgs e)
        //{
        //    // Kiểm tra đầu vào
        //    if (!int.TryParse(txtMaKH.Text.Trim(), out int maTim))
        //    {
        //        MessageBox.Show("Vui lòng nhập mã khách hàng hợp lệ (số).",
        //            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        txtMaKH.Focus();
        //        return;
        //    }

        //    // Tìm khách hàng
        //    NguoiGui found = null;
        //    foreach (NguoiGui i in listNguoiGuis)
        //    {
        //        if (i.MaKH1 == maTim)
        //        {
        //            found = i;
        //            break;
        //        }
        //    }

        //    // Hiển thị kết quả
        //    if (found != null)
        //    {
        //        label1.Text = $"✅ Khách hàng {found.TenKH1} phải trả {found.Tien1} nghìn đồng.";
        //    }
        //    else
        //    {
        //        label1.Text = $"❌ Không tìm thấy khách hàng có mã {maTim}.";
        //    }
        //}

        private void btnTim_Click_1(object sender, EventArgs e)
        {
            // Kiểm tra đầu vào
            if (!int.TryParse(txtMaKH.Text.Trim(), out int maTim))
            {
                MessageBox.Show("Vui lòng nhập mã khách hàng hợp lệ (số).",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKH.Focus();
                return;
            }

            // Tìm khách hàng
            NguoiGui found = null;
            foreach (NguoiGui i in listNguoiGuis)
            {
                if (i.MaKH1 == maTim)
                {
                    found = i;
                    break;
                }
            }

            // Hiển thị kết quả
            if (found != null)
            {
                MessageBox.Show(
                    $"Khách hàng {found.TenKH1} phải trả {found.Tien1} nghìn đồng.",
                    "Kết quả tìm kiếm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    $"Không tìm thấy khách hàng có mã {maTim}.",
                    "Kết quả tìm kiếm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
