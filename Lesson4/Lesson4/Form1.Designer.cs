namespace Lesson4
{
    partial class Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.listBoxDanhSach = new System.Windows.Forms.ListBox();
            this.Phone = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox(); // họ tên
            this.textBox2 = new System.Windows.Forms.TextBox(); // sđt
            this.Money = new System.Windows.Forms.RadioButton();
            this.Sec = new System.Windows.Forms.RadioButton();
            this.Card = new System.Windows.Forms.RadioButton();
            this.checkPhone = new System.Windows.Forms.CheckBox();
            this.checkFax = new System.Windows.Forms.CheckBox();
            this.checkEmail = new System.Windows.Forms.CheckBox();
            this.listBoxDatMua = new System.Windows.Forms.ListBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(55, 48);
            this.lblName.Size = new System.Drawing.Size(87, 25);
            this.lblName.Text = "Họ tên: ";
            // 
            // listBoxDanhSach
            // 
            this.listBoxDanhSach.FormattingEnabled = true;
            this.listBoxDanhSach.ItemHeight = 25;
            this.listBoxDanhSach.Items.AddRange(new object[] {
                "Kỹ thuật lập trình C#",
                "Tự học Visual C# trong 21 ngày",
                ".NET toàn tập - tập 1",
                ".NET toàn tập - tập 2"});
            this.listBoxDanhSach.Location = new System.Drawing.Point(60, 387);
            this.listBoxDanhSach.Size = new System.Drawing.Size(761, 279);
            //this.listBoxDanhSach.DoubleClick += new System.EventHandler(this.listBoxDanhSach_DoubleClick);
            // 
            // Phone
            // 
            this.Phone.AutoSize = true;
            this.Phone.Location = new System.Drawing.Point(1403, 54);
            this.Phone.Size = new System.Drawing.Size(115, 25);
            this.Phone.Text = "Điện thoại:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(217, 48);
            this.textBox1.Size = new System.Drawing.Size(588, 31);
            this.textBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(1537, 54);
            this.textBox2.Size = new System.Drawing.Size(632, 31);
            this.textBox2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
            // 
            // listBoxDatMua
            // 
            this.listBoxDatMua.FormattingEnabled = true;
            this.listBoxDatMua.ItemHeight = 25;
            this.listBoxDatMua.Location = new System.Drawing.Point(1408, 388);
            this.listBoxDatMua.Size = new System.Drawing.Size(804, 279);
            this.listBoxDatMua.DoubleClick += new System.EventHandler(this.listBoxDatMua_DoubleClick);
            // 
            // Radio & Checkbox & Button
            // (giữ nguyên như file cũ)
            // 
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.ListBox listBoxDanhSach;
        private System.Windows.Forms.Label Phone;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.RadioButton Money;
        private System.Windows.Forms.RadioButton Sec;
        private System.Windows.Forms.RadioButton Card;
        private System.Windows.Forms.CheckBox checkPhone;
        private System.Windows.Forms.CheckBox checkFax;
        private System.Windows.Forms.CheckBox checkEmail;
        private System.Windows.Forms.ListBox listBoxDatMua;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}
