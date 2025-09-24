namespace Day2Lab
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
            this.btnThem = new System.Windows.Forms.Button();
            this.txtTenMonHoc = new System.Windows.Forms.Label();
            this.SoTC = new System.Windows.Forms.Label();
            this.Diem = new System.Windows.Forms.Label();
            this.gbDiemSV = new System.Windows.Forms.GroupBox();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.txtDiem = new System.Windows.Forms.TextBox();
            this.txtSoTinChi = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lstDanhSach = new System.Windows.Forms.ListBox();
            this.TongTC = new System.Windows.Forms.Label();
            this.TongDiem = new System.Windows.Forms.Label();
            this.txtTongTC = new System.Windows.Forms.TextBox();
            this.txtTongDiem = new System.Windows.Forms.TextBox();
            this.DiemTB = new System.Windows.Forms.Label();
            this.txtDiemTB = new System.Windows.Forms.TextBox();
            this.btnTinh = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.gbDiemSV.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(146, 500);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(235, 63);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtTenMonHoc
            // 
            this.txtTenMonHoc.AutoSize = true;
            this.txtTenMonHoc.Location = new System.Drawing.Point(42, 84);
            this.txtTenMonHoc.Name = "txtTenMonHoc";
            this.txtTenMonHoc.Size = new System.Drawing.Size(141, 25);
            this.txtTenMonHoc.TabIndex = 2;
            this.txtTenMonHoc.Text = "Tên Môn Học";
            // 
            // SoTC
            // 
            this.SoTC.AutoSize = true;
            this.SoTC.Location = new System.Drawing.Point(42, 260);
            this.SoTC.Name = "SoTC";
            this.SoTC.Size = new System.Drawing.Size(112, 25);
            this.SoTC.TabIndex = 3;
            this.SoTC.Text = "Số Tín Chỉ";
            this.SoTC.Click += new System.EventHandler(this.label2_Click);
            // 
            // Diem
            // 
            this.Diem.AutoSize = true;
            this.Diem.Location = new System.Drawing.Point(42, 386);
            this.Diem.Name = "Diem";
            this.Diem.Size = new System.Drawing.Size(61, 25);
            this.Diem.TabIndex = 4;
            this.Diem.Text = "Điểm";
            this.Diem.Click += new System.EventHandler(this.label3_Click);
            // 
            // gbDiemSV
            // 
            this.gbDiemSV.Controls.Add(this.cboMonHoc);
            this.gbDiemSV.Controls.Add(this.txtDiem);
            this.gbDiemSV.Controls.Add(this.txtSoTinChi);
            this.gbDiemSV.Controls.Add(this.Diem);
            this.gbDiemSV.Controls.Add(this.SoTC);
            this.gbDiemSV.Controls.Add(this.txtTenMonHoc);
            this.gbDiemSV.Controls.Add(this.btnThem);
            this.gbDiemSV.Location = new System.Drawing.Point(21, 22);
            this.gbDiemSV.Name = "gbDiemSV";
            this.gbDiemSV.Size = new System.Drawing.Size(560, 762);
            this.gbDiemSV.TabIndex = 0;
            this.gbDiemSV.TabStop = false;
            this.gbDiemSV.Text = "Thông tin điểm sinh viên";
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.FormattingEnabled = true;
            this.cboMonHoc.Location = new System.Drawing.Point(47, 130);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(466, 33);
            this.cboMonHoc.TabIndex = 7;
            this.cboMonHoc.SelectedIndexChanged += new System.EventHandler(this.cboMonHoc_SelectedIndexChanged);
            // 
            // txtDiem
            // 
            this.txtDiem.Location = new System.Drawing.Point(208, 383);
            this.txtDiem.Name = "txtDiem";
            this.txtDiem.Size = new System.Drawing.Size(305, 31);
            this.txtDiem.TabIndex = 6;
            this.txtDiem.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDiem_KeyPress);
            // 
            // txtSoTinChi
            // 
            this.txtSoTinChi.Location = new System.Drawing.Point(208, 260);
            this.txtSoTinChi.Name = "txtSoTinChi";
            this.txtSoTinChi.ReadOnly = true;
            this.txtSoTinChi.Size = new System.Drawing.Size(305, 31);
            this.txtSoTinChi.TabIndex = 5;
            this.txtSoTinChi.TextChanged += new System.EventHandler(this.txtSoTC_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstDanhSach);
            this.groupBox2.Location = new System.Drawing.Point(587, 34);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(722, 402);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh Sách Môn Học";
            // 
            // lstDanhSach
            // 
            this.lstDanhSach.FormattingEnabled = true;
            this.lstDanhSach.ItemHeight = 25;
            this.lstDanhSach.Location = new System.Drawing.Point(22, 48);
            this.lstDanhSach.Name = "lstDanhSach";
            this.lstDanhSach.Size = new System.Drawing.Size(672, 329);
            this.lstDanhSach.TabIndex = 0;
            // 
            // TongTC
            // 
            this.TongTC.AutoSize = true;
            this.TongTC.Location = new System.Drawing.Point(604, 490);
            this.TongTC.Name = "TongTC";
            this.TongTC.Size = new System.Drawing.Size(160, 25);
            this.TongTC.TabIndex = 2;
            this.TongTC.Text = "Tổng số Tín chỉ";
            this.TongTC.Click += new System.EventHandler(this.txtTongTC_Click);
            // 
            // TongDiem
            // 
            this.TongDiem.AutoSize = true;
            this.TongDiem.Location = new System.Drawing.Point(987, 489);
            this.TongDiem.Name = "TongDiem";
            this.TongDiem.Size = new System.Drawing.Size(116, 25);
            this.TongDiem.TabIndex = 3;
            this.TongDiem.Text = "Tổng Điểm";
            // 
            // txtTongTC
            // 
            this.txtTongTC.Location = new System.Drawing.Point(787, 486);
            this.txtTongTC.Name = "txtTongTC";
            this.txtTongTC.ReadOnly = true;
            this.txtTongTC.Size = new System.Drawing.Size(176, 31);
            this.txtTongTC.TabIndex = 4;
            // 
            // txtTongDiem
            // 
            this.txtTongDiem.Location = new System.Drawing.Point(1133, 489);
            this.txtTongDiem.Name = "txtTongDiem";
            this.txtTongDiem.ReadOnly = true;
            this.txtTongDiem.Size = new System.Drawing.Size(176, 31);
            this.txtTongDiem.TabIndex = 5;
            // 
            // DiemTB
            // 
            this.DiemTB.AutoSize = true;
            this.DiemTB.Location = new System.Drawing.Point(604, 646);
            this.DiemTB.Name = "DiemTB";
            this.DiemTB.Size = new System.Drawing.Size(163, 25);
            this.DiemTB.TabIndex = 6;
            this.DiemTB.Text = "Điểm trung bình";
            // 
            // txtDiemTB
            // 
            this.txtDiemTB.Location = new System.Drawing.Point(787, 640);
            this.txtDiemTB.Name = "txtDiemTB";
            this.txtDiemTB.ReadOnly = true;
            this.txtDiemTB.Size = new System.Drawing.Size(402, 31);
            this.txtDiemTB.TabIndex = 7;
            // 
            // btnTinh
            // 
            this.btnTinh.Location = new System.Drawing.Point(655, 717);
            this.btnTinh.Name = "btnTinh";
            this.btnTinh.Size = new System.Drawing.Size(165, 67);
            this.btnTinh.TabIndex = 8;
            this.btnTinh.Text = "Tính Điểm";
            this.btnTinh.UseVisualStyleBackColor = true;
            this.btnTinh.Click += new System.EventHandler(this.btnTinh_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(1063, 717);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(188, 67);
            this.btnThoat.TabIndex = 9;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 834);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnTinh);
            this.Controls.Add(this.txtDiemTB);
            this.Controls.Add(this.DiemTB);
            this.Controls.Add(this.txtTongDiem);
            this.Controls.Add(this.txtTongTC);
            this.Controls.Add(this.TongDiem);
            this.Controls.Add(this.TongTC);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gbDiemSV);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbDiemSV.ResumeLayout(false);
            this.gbDiemSV.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label txtTenMonHoc;
        private System.Windows.Forms.Label SoTC;
        private System.Windows.Forms.Label Diem;
        private System.Windows.Forms.GroupBox gbDiemSV;
        private System.Windows.Forms.TextBox txtDiem;
        private System.Windows.Forms.TextBox txtSoTinChi;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lstDanhSach;
        private System.Windows.Forms.Label TongTC;
        private System.Windows.Forms.Label TongDiem;
        private System.Windows.Forms.TextBox txtTongTC;
        private System.Windows.Forms.TextBox txtTongDiem;
        private System.Windows.Forms.Label DiemTB;
        private System.Windows.Forms.TextBox txtDiemTB;
        private System.Windows.Forms.Button btnTinh;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.ComboBox cboMonHoc;
    }
}

