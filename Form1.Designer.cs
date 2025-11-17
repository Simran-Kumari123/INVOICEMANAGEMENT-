namespace INVOICEMANAGEMENT
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            button1 = new Button();
            label1 = new Label();
            label12 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtclientId = new TextBox();
            txtclientName = new TextBox();
            txtphone = new TextBox();
            txtaddress = new TextBox();
            txtproduct = new TextBox();
            txtprice = new TextBox();
            txttax = new TextBox();
            txttotal = new TextBox();
            btnInsert = new Button();
            groupBox1 = new GroupBox();
            btnclear = new Button();
            btndelete = new Button();
            dataGridView1 = new DataGridView();

            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();

            // panel1
            panel1.BackColor = Color.PaleVioletRed;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 1);
            panel1.Size = new Size(980, 62);

            // button1 (Calculator)
            button1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            button1.Location = new Point(665, 20);
            button1.Size = new Size(34, 23);
            button1.Text = "+";
            button1.Click += button1_Click;

            // label1 (Title)
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label1.Location = new Point(434, 25);
            label1.Text = "Invoice";

            // Invoice Input Labels & Textboxes
            label4.Text = "Client ID";
            label4.Location = new Point(10, 32);

            label5.Text = "Client Name";
            label5.Location = new Point(10, 68);

            label6.Text = "Phone";
            label6.Location = new Point(10, 106);

            label7.Text = "Address";
            label7.Location = new Point(10, 139);

            label8.Text = "Product";
            label8.Location = new Point(10, 173);

            label9.Text = "Price";
            label9.Location = new Point(10, 206);

            label10.Text = "Tax";
            label10.Location = new Point(10, 246);

            label11.Text = "Total";
            label11.Location = new Point(10, 284);

            txtclientId.Location = new Point(122, 26);
            txtclientId.Size = new Size(252, 26);

            txtclientName.Location = new Point(122, 68);
            txtclientName.Size = new Size(252, 26);

            txtphone.Location = new Point(122, 104);
            txtphone.Size = new Size(252, 26);

            txtaddress.Location = new Point(122, 139);
            txtaddress.Size = new Size(252, 26);

            txtproduct.Location = new Point(122, 173);
            txtproduct.Size = new Size(252, 26);

            txtprice.Location = new Point(122, 206);
            txtprice.Size = new Size(252, 26);

            txttax.Location = new Point(122, 244);
            txttax.Size = new Size(252, 26);

            txttotal.Location = new Point(122, 284);
            txttotal.Size = new Size(252, 26);

            // Date
            label12.Text = "Date Created";
            label12.Location = new Point(10, 328);

            dateTimePicker1.Location = new Point(122, 324);
            dateTimePicker1.Size = new Size(252, 26);

            // Buttons
            btnInsert.Text = "Insert";
            btnInsert.BackColor = Color.DarkGray;
            btnInsert.Location = new Point(17, 364);
            btnInsert.Size = new Size(134, 42);
            btnInsert.Click += btnInsert_Click;

            btndelete.Text = "Delete";
            btndelete.BackColor = Color.DarkGray;
            btndelete.Location = new Point(197, 364);
            btndelete.Size = new Size(134, 42);
            btndelete.Click += btndelete_Click;

            btnclear.Text = "Clear";
            btnclear.BackColor = Color.DarkGray;
            btnclear.Location = new Point(356, 364);
            btnclear.Size = new Size(134, 42);
            btnclear.Click += btnclear_Click;

            // groupBox
            groupBox1.BackColor = SystemColors.ControlLight;
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(btnclear);
            groupBox1.Controls.Add(btndelete);
            groupBox1.Controls.Add(btnInsert);
            groupBox1.Controls.Add(txttotal);
            groupBox1.Controls.Add(txttax);
            groupBox1.Controls.Add(txtprice);
            groupBox1.Controls.Add(txtproduct);
            groupBox1.Controls.Add(txtaddress);
            groupBox1.Controls.Add(txtphone);
            groupBox1.Controls.Add(txtclientName);
            groupBox1.Controls.Add(txtclientId);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            groupBox1.Location = new Point(12, 72);
            groupBox1.Size = new Size(962, 419);
            groupBox1.Text = "Invoice Details";

            // DataGridView
            dataGridView1.Location = new Point(12, 497);
            dataGridView1.Size = new Size(962, 134);

            // Form1
            ClientSize = new Size(986, 650);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Invoice Management";

            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1, label12, label4, label5, label6, label7, label8, label9, label10, label11;
        private TextBox txtclientId, txtclientName, txtphone, txtaddress, txtproduct, txtprice, txttax, txttotal;
        private DateTimePicker dateTimePicker1;
        private Button btnInsert, btndelete, btnclear, button1;
        private GroupBox groupBox1;
        private DataGridView dataGridView1;
    }
}
