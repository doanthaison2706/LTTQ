using System;
using System.Windows.Forms;

namespace Bai_TH_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblDiem1 = new System.Windows.Forms.Label();
            this.lblDiem2 = new System.Windows.Forms.Label();
            this.lblX1 = new System.Windows.Forms.Label();
            this.lblY1 = new System.Windows.Forms.Label();
            this.lblX2 = new System.Windows.Forms.Label();
            this.lblY2 = new System.Windows.Forms.Label();
            this.txtX1 = new System.Windows.Forms.TextBox();
            this.txtY1 = new System.Windows.Forms.TextBox();
            this.txtX2 = new System.Windows.Forms.TextBox();
            this.txtY2 = new System.Windows.Forms.TextBox();
            this.lblHeSoGoc = new System.Windows.Forms.Label();
            this.lblKhoangCach = new System.Windows.Forms.Label();
            this.txtHeSoGoc = new System.Windows.Forms.TextBox();
            this.txtKhoangCach = new System.Windows.Forms.TextBox();
            this.btnTinh = new System.Windows.Forms.Button();
            this.btnLamLai = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblDiem1
            // 
            this.lblDiem1.AutoSize = true;
            this.lblDiem1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblDiem1.Location = new System.Drawing.Point(127, 9);
            this.lblDiem1.Name = "lblDiem1";
            this.lblDiem1.Size = new System.Drawing.Size(123, 37);
            this.lblDiem1.TabIndex = 0;
            this.lblDiem1.Text = "Điểm 1";
            // 
            // lblDiem2
            // 
            this.lblDiem2.AutoSize = true;
            this.lblDiem2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblDiem2.Location = new System.Drawing.Point(597, 9);
            this.lblDiem2.Name = "lblDiem2";
            this.lblDiem2.Size = new System.Drawing.Size(123, 37);
            this.lblDiem2.TabIndex = 1;
            this.lblDiem2.Text = "Điểm 2";
            // 
            // lblX1
            // 
            this.lblX1.AutoSize = true;
            this.lblX1.Location = new System.Drawing.Point(41, 80);
            this.lblX1.Name = "lblX1";
            this.lblX1.Size = new System.Drawing.Size(54, 35);
            this.lblX1.TabIndex = 2;
            this.lblX1.Text = "x1:";
            // 
            // lblY1
            // 
            this.lblY1.AutoSize = true;
            this.lblY1.Location = new System.Drawing.Point(40, 123);
            this.lblY1.Name = "lblY1";
            this.lblY1.Size = new System.Drawing.Size(55, 35);
            this.lblY1.TabIndex = 4;
            this.lblY1.Text = "y1:";
            // 
            // lblX2
            // 
            this.lblX2.AutoSize = true;
            this.lblX2.Location = new System.Drawing.Point(518, 80);
            this.lblX2.Name = "lblX2";
            this.lblX2.Size = new System.Drawing.Size(54, 35);
            this.lblX2.TabIndex = 6;
            this.lblX2.Text = "x2:";
            // 
            // lblY2
            // 
            this.lblY2.AutoSize = true;
            this.lblY2.Location = new System.Drawing.Point(517, 126);
            this.lblY2.Name = "lblY2";
            this.lblY2.Size = new System.Drawing.Size(55, 35);
            this.lblY2.TabIndex = 8;
            this.lblY2.Text = "y2:";
            // 
            // txtX1
            // 
            this.txtX1.Location = new System.Drawing.Point(130, 74);
            this.txtX1.Name = "txtX1";
            this.txtX1.Size = new System.Drawing.Size(120, 41);
            this.txtX1.TabIndex = 3;
            // 
            // txtY1
            // 
            this.txtY1.Location = new System.Drawing.Point(130, 120);
            this.txtY1.Name = "txtY1";
            this.txtY1.Size = new System.Drawing.Size(120, 41);
            this.txtY1.TabIndex = 5;
            // 
            // txtX2
            // 
            this.txtX2.Location = new System.Drawing.Point(600, 74);
            this.txtX2.Name = "txtX2";
            this.txtX2.Size = new System.Drawing.Size(120, 41);
            this.txtX2.TabIndex = 7;
            // 
            // txtY2
            // 
            this.txtY2.Location = new System.Drawing.Point(600, 120);
            this.txtY2.Name = "txtY2";
            this.txtY2.Size = new System.Drawing.Size(120, 41);
            this.txtY2.TabIndex = 9;
            // 
            // lblHeSoGoc
            // 
            this.lblHeSoGoc.AutoSize = true;
            this.lblHeSoGoc.Location = new System.Drawing.Point(40, 203);
            this.lblHeSoGoc.Name = "lblHeSoGoc";
            this.lblHeSoGoc.Size = new System.Drawing.Size(157, 35);
            this.lblHeSoGoc.TabIndex = 10;
            this.lblHeSoGoc.Text = "Hệ số góc:";
            // 
            // lblKhoangCach
            // 
            this.lblKhoangCach.AutoSize = true;
            this.lblKhoangCach.Location = new System.Drawing.Point(374, 203);
            this.lblKhoangCach.Name = "lblKhoangCach";
            this.lblKhoangCach.Size = new System.Drawing.Size(198, 35);
            this.lblKhoangCach.TabIndex = 12;
            this.lblKhoangCach.Text = "Khoảng cách:";
            // 
            // txtHeSoGoc
            // 
            this.txtHeSoGoc.Location = new System.Drawing.Point(218, 200);
            this.txtHeSoGoc.Name = "txtHeSoGoc";
            this.txtHeSoGoc.ReadOnly = true;
            this.txtHeSoGoc.Size = new System.Drawing.Size(120, 41);
            this.txtHeSoGoc.TabIndex = 11;
            // 
            // txtKhoangCach
            // 
            this.txtKhoangCach.Location = new System.Drawing.Point(600, 200);
            this.txtKhoangCach.Name = "txtKhoangCach";
            this.txtKhoangCach.ReadOnly = true;
            this.txtKhoangCach.Size = new System.Drawing.Size(120, 41);
            this.txtKhoangCach.TabIndex = 13;
            // 
            // btnTinh
            // 
            this.btnTinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(195)))), ((int)(((byte)(247)))));
            this.btnTinh.Location = new System.Drawing.Point(130, 280);
            this.btnTinh.Name = "btnTinh";
            this.btnTinh.Size = new System.Drawing.Size(120, 45);
            this.btnTinh.TabIndex = 14;
            this.btnTinh.Text = "&Tính";
            this.btnTinh.UseVisualStyleBackColor = false;
            this.btnTinh.Click += new System.EventHandler(this.btnTinh_Click);
            // 
            // btnLamLai
            // 
            this.btnLamLai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(195)))), ((int)(((byte)(247)))));
            this.btnLamLai.Location = new System.Drawing.Point(350, 280);
            this.btnLamLai.Name = "btnLamLai";
            this.btnLamLai.Size = new System.Drawing.Size(120, 45);
            this.btnLamLai.TabIndex = 15;
            this.btnLamLai.Text = "&Làm lại";
            this.btnLamLai.UseVisualStyleBackColor = false;
            this.btnLamLai.Click += new System.EventHandler(this.btnLamLai_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(195)))), ((int)(((byte)(247)))));
            this.btnThoat.Location = new System.Drawing.Point(600, 280);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(120, 45);
            this.btnThoat.TabIndex = 16;
            this.btnThoat.Text = "Th&oát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(780, 400);
            this.Controls.Add(this.lblDiem1);
            this.Controls.Add(this.lblDiem2);
            this.Controls.Add(this.lblX1);
            this.Controls.Add(this.txtX1);
            this.Controls.Add(this.lblY1);
            this.Controls.Add(this.txtY1);
            this.Controls.Add(this.lblX2);
            this.Controls.Add(this.txtX2);
            this.Controls.Add(this.lblY2);
            this.Controls.Add(this.txtY2);
            this.Controls.Add(this.lblHeSoGoc);
            this.Controls.Add(this.txtHeSoGoc);
            this.Controls.Add(this.lblKhoangCach);
            this.Controls.Add(this.txtKhoangCach);
            this.Controls.Add(this.btnTinh);
            this.Controls.Add(this.btnLamLai);
            this.Controls.Add(this.btnThoat);
            this.Font = new System.Drawing.Font("Arial", 11F);
            this.Name = "Form1";
            this.Text = "Bài 2: Hệ số góc & Khoảng cách (Glacier Theme)";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Label lblDiem1;
        private System.Windows.Forms.Label lblDiem2;
        private System.Windows.Forms.Label lblX1;
        private System.Windows.Forms.Label lblY1;
        private System.Windows.Forms.Label lblX2;
        private System.Windows.Forms.Label lblY2;
        private System.Windows.Forms.TextBox txtX1;
        private System.Windows.Forms.TextBox txtY1;
        private System.Windows.Forms.TextBox txtX2;
        private System.Windows.Forms.TextBox txtY2;
        private System.Windows.Forms.Label lblHeSoGoc;
        private System.Windows.Forms.Label lblKhoangCach;
        private System.Windows.Forms.TextBox txtHeSoGoc;
        private System.Windows.Forms.TextBox txtKhoangCach;
        private System.Windows.Forms.Button btnTinh;
        private System.Windows.Forms.Button btnLamLai;
        private System.Windows.Forms.Button btnThoat;
    }
}


