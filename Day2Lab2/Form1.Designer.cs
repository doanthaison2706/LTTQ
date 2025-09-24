namespace Day2Lab2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbo1 = new System.Windows.Forms.GroupBox();
            this.btnThemMoi = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.lbTien = new System.Windows.Forms.Label();
            this.lbSoLuong = new System.Windows.Forms.Label();
            this.lbDoUong = new System.Windows.Forms.Label();
            this.cboSoLuong = new System.Windows.Forms.ComboBox();
            this.txtTien = new System.Windows.Forms.TextBox();
            this.cboDoUong = new System.Windows.Forms.ComboBox();
            this.txtGiaThuyen = new System.Windows.Forms.TextBox();
            this.GiaDuThuyen = new System.Windows.Forms.Label();
            this.rdoNuaNgay = new System.Windows.Forms.RadioButton();
            this.rdoCaNgay = new System.Windows.Forms.RadioButton();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.HoTen = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lstKhachHang = new System.Windows.Forms.ListBox();
            this.btnThoat = new System.Windows.Forms.Button();
            this.gbo1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbo1
            // 
            this.gbo1.Controls.Add(this.btnThemMoi);
            this.gbo1.Controls.Add(this.btnThem);
            this.gbo1.Controls.Add(this.lbTien);
            this.gbo1.Controls.Add(this.lbSoLuong);
            this.gbo1.Controls.Add(this.lbDoUong);
            this.gbo1.Controls.Add(this.cboSoLuong);
            this.gbo1.Controls.Add(this.txtTien);
            this.gbo1.Controls.Add(this.cboDoUong);
            this.gbo1.Controls.Add(this.txtGiaThuyen);
            this.gbo1.Controls.Add(this.GiaDuThuyen);
            this.gbo1.Controls.Add(this.rdoNuaNgay);
            this.gbo1.Controls.Add(this.rdoCaNgay);
            this.gbo1.Controls.Add(this.txtHoTen);
            this.gbo1.Controls.Add(this.HoTen);
            this.gbo1.Location = new System.Drawing.Point(12, 70);
            this.gbo1.Name = "gbo1";
            this.gbo1.Size = new System.Drawing.Size(645, 576);
            this.gbo1.TabIndex = 0;
            this.gbo1.TabStop = false;
            this.gbo1.Text = "Nhập thông tin khách hàng đặt tua";
            // 
            // btnThemMoi
            // 
            this.btnThemMoi.Location = new System.Drawing.Point(319, 504);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(132, 51);
            this.btnThemMoi.TabIndex = 13;
            this.btnThemMoi.Text = "Thêm Mới";
            this.btnThemMoi.UseVisualStyleBackColor = true;
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(107, 504);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(165, 51);
            this.btnThem.TabIndex = 12;
            this.btnThem.Text = "Thêm vào DS";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // lbTien
            // 
            this.lbTien.AutoSize = true;
            this.lbTien.Location = new System.Drawing.Point(518, 370);
            this.lbTien.Name = "lbTien";
            this.lbTien.Size = new System.Drawing.Size(54, 25);
            this.lbTien.TabIndex = 11;
            this.lbTien.Text = "Tiền";
            // 
            // lbSoLuong
            // 
            this.lbSoLuong.AutoSize = true;
            this.lbSoLuong.Location = new System.Drawing.Point(275, 370);
            this.lbSoLuong.Name = "lbSoLuong";
            this.lbSoLuong.Size = new System.Drawing.Size(110, 25);
            this.lbSoLuong.TabIndex = 10;
            this.lbSoLuong.Text = "Số Lượng ";
            // 
            // lbDoUong
            // 
            this.lbDoUong.AutoSize = true;
            this.lbDoUong.Location = new System.Drawing.Point(20, 370);
            this.lbDoUong.Name = "lbDoUong";
            this.lbDoUong.Size = new System.Drawing.Size(93, 25);
            this.lbDoUong.TabIndex = 9;
            this.lbDoUong.Text = "Đồ uống";
            this.lbDoUong.Click += new System.EventHandler(this.label3_Click);
            // 
            // cboSoLuong
            // 
            this.cboSoLuong.FormattingEnabled = true;
            this.cboSoLuong.Location = new System.Drawing.Point(280, 426);
            this.cboSoLuong.Name = "cboSoLuong";
            this.cboSoLuong.Size = new System.Drawing.Size(121, 33);
            this.cboSoLuong.TabIndex = 8;
            this.cboSoLuong.SelectedIndexChanged += new System.EventHandler(this.cboSoLuong_SelectedIndexChanged_1);
            // 
            // txtTien
            // 
            this.txtTien.Location = new System.Drawing.Point(520, 426);
            this.txtTien.Name = "txtTien";
            this.txtTien.ReadOnly = true;
            this.txtTien.Size = new System.Drawing.Size(100, 31);
            this.txtTien.TabIndex = 7;
            // 
            // cboDoUong
            // 
            this.cboDoUong.FormattingEnabled = true;
            this.cboDoUong.Location = new System.Drawing.Point(25, 426);
            this.cboDoUong.Name = "cboDoUong";
            this.cboDoUong.Size = new System.Drawing.Size(169, 33);
            this.cboDoUong.TabIndex = 6;
            this.cboDoUong.SelectedIndexChanged += new System.EventHandler(this.cboDoUong_SelectedIndexChanged);
            // 
            // txtGiaThuyen
            // 
            this.txtGiaThuyen.Location = new System.Drawing.Point(209, 278);
            this.txtGiaThuyen.Name = "txtGiaThuyen";
            this.txtGiaThuyen.ReadOnly = true;
            this.txtGiaThuyen.Size = new System.Drawing.Size(411, 31);
            this.txtGiaThuyen.TabIndex = 5;
            // 
            // GiaDuThuyen
            // 
            this.GiaDuThuyen.AutoSize = true;
            this.GiaDuThuyen.Location = new System.Drawing.Point(20, 278);
            this.GiaDuThuyen.Name = "GiaDuThuyen";
            this.GiaDuThuyen.Size = new System.Drawing.Size(156, 25);
            this.GiaDuThuyen.TabIndex = 4;
            this.GiaDuThuyen.Text = "Giá Du Thuyền";
            // 
            // rdoNuaNgay
            // 
            this.rdoNuaNgay.AutoSize = true;
            this.rdoNuaNgay.Location = new System.Drawing.Point(360, 172);
            this.rdoNuaNgay.Name = "rdoNuaNgay";
            this.rdoNuaNgay.Size = new System.Drawing.Size(135, 29);
            this.rdoNuaNgay.TabIndex = 3;
            this.rdoNuaNgay.TabStop = true;
            this.rdoNuaNgay.Text = "Nửa ngày";
            this.rdoNuaNgay.UseVisualStyleBackColor = true;
            this.rdoNuaNgay.CheckedChanged += new System.EventHandler(this.rdoNuaNgay_CheckedChanged);
            // 
            // rdoCaNgay
            // 
            this.rdoCaNgay.AutoSize = true;
            this.rdoCaNgay.Location = new System.Drawing.Point(25, 172);
            this.rdoCaNgay.Name = "rdoCaNgay";
            this.rdoCaNgay.Size = new System.Drawing.Size(123, 29);
            this.rdoCaNgay.TabIndex = 2;
            this.rdoCaNgay.TabStop = true;
            this.rdoCaNgay.Text = "Cả ngày";
            this.rdoCaNgay.UseVisualStyleBackColor = true;
            this.rdoCaNgay.CheckedChanged += new System.EventHandler(this.rdoCaNgay_CheckedChanged);
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(120, 71);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(500, 31);
            this.txtHoTen.TabIndex = 1;
            // 
            // HoTen
            // 
            this.HoTen.AutoSize = true;
            this.HoTen.Location = new System.Drawing.Point(20, 74);
            this.HoTen.Name = "HoTen";
            this.HoTen.Size = new System.Drawing.Size(94, 25);
            this.HoTen.TabIndex = 0;
            this.HoTen.Text = "Họ Tên: ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstKhachHang);
            this.groupBox2.Location = new System.Drawing.Point(663, 174);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(753, 438);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh Sách Khách Hàng Đặt Tour";
            // 
            // lstKhachHang
            // 
            this.lstKhachHang.FormattingEnabled = true;
            this.lstKhachHang.ItemHeight = 25;
            this.lstKhachHang.Location = new System.Drawing.Point(16, 50);
            this.lstKhachHang.Name = "lstKhachHang";
            this.lstKhachHang.Size = new System.Drawing.Size(711, 354);
            this.lstKhachHang.TabIndex = 0;
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(1267, 618);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(123, 53);
            this.btnThoat.TabIndex = 2;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1428, 708);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gbo1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbo1.ResumeLayout(false);
            this.gbo1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbo1;
        private System.Windows.Forms.Label lbDoUong;
        private System.Windows.Forms.ComboBox cboSoLuong;
        private System.Windows.Forms.TextBox txtTien;
        private System.Windows.Forms.ComboBox cboDoUong;
        private System.Windows.Forms.TextBox txtGiaThuyen;
        private System.Windows.Forms.Label GiaDuThuyen;
        private System.Windows.Forms.RadioButton rdoNuaNgay;
        private System.Windows.Forms.RadioButton rdoCaNgay;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label HoTen;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lbTien;
        private System.Windows.Forms.Label lbSoLuong;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ListBox lstKhachHang;
        private System.Windows.Forms.Button btnThoat;
    }
}

