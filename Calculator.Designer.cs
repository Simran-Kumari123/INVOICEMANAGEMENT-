using System.Windows.Forms;

namespace INVOICEMANAGEMENT
{
    partial class Calculator
    {
        private TextBox textBox1;
        private Button btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9;
        private Button btnAdd, btnSub, btnMul, btnDiv, btnEqual, btnClear, btnDot, btnBack, btnTax;

        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnAdd = new Button();
            btnSub = new Button();
            btnMul = new Button();
            btnDiv = new Button();
            btnEqual = new Button();
            btnClear = new Button();
            btnDot = new Button();
            btnBack = new Button();
            btnTax = new Button();

            // Textbox
            textBox1.Location = new System.Drawing.Point(12, 12);
            textBox1.Size = new System.Drawing.Size(240, 25);
            textBox1.Text = "0";
            textBox1.TextAlign = HorizontalAlignment.Right;

            // Number buttons
            Button[] nums = { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
            int x = 12, y = 50;

            for (int i = 1; i <= 9; i++)
            {
                nums[i - 1].Text = i.ToString();
                nums[i - 1].Size = new System.Drawing.Size(50, 40);
                nums[i - 1].Location = new System.Drawing.Point(x, y);
                nums[i - 1].Click += Number_Click;          // ✔ FIXED

                x += 60;
                if (i % 3 == 0)
                {
                    x = 12;
                    y += 50;
                }
            }

            // Zero button
            btn0.Text = "0";
            btn0.Size = new System.Drawing.Size(110, 40);
            btn0.Location = new System.Drawing.Point(12, y);
            btn0.Click += Number_Click;                    // ✔ FIXED

            // Operators
            btnAdd.Text = "+";
            btnSub.Text = "-";
            btnMul.Text = "*";
            btnDiv.Text = "/";

            Button[] ops = { btnAdd, btnSub, btnMul, btnDiv };
            x = 192; 
            y = 50;

            foreach (var b in ops)
            {
                b.Size = new System.Drawing.Size(50, 40);
                b.Location = new System.Drawing.Point(x, y);
                b.Click += Operator_Click;                // ✔ FIXED
                y += 50;
            }

            // Equal
            btnEqual.Text = "=";
            btnEqual.Location = new System.Drawing.Point(192, y - 50);
            btnEqual.Size = new System.Drawing.Size(50, 90);
            btnEqual.Click += btnEqual_Click;             // ✔ FIXED

            // Clear
            btnClear.Text = "C";
            btnClear.Location = new System.Drawing.Point(12, 200);
            btnClear.Size = new System.Drawing.Size(50, 40);
            btnClear.Click += btnClear_Click;             // ✔ FIXED

            // Dot
            btnDot.Text = ".";
            btnDot.Location = new System.Drawing.Point(72, 200);
            btnDot.Size = new System.Drawing.Size(50, 40);
            btnDot.Click += btnDot_Click;                 // ✔ FIXED

            // Backspace
            btnBack.Text = "<-";
            btnBack.Location = new System.Drawing.Point(132, 200);
            btnBack.Size = new System.Drawing.Size(50, 40);
            btnBack.Click += btnBack_Click;               // ✔ FIXED

            // TAX
            btnTax.Text = "TAX";
            btnTax.Location = new System.Drawing.Point(192, 200);
            btnTax.Size = new System.Drawing.Size(50, 40);
            btnTax.Click += btnTax_Click;                 // ✔ FIXED

            // Add all controls
            Controls.AddRange(new Control[]
            {
                textBox1, btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9,
                btnAdd, btnSub, btnMul, btnDiv, btnEqual, btnClear, btnDot, btnBack, btnTax
            });

            Text = "Calculator";
            ClientSize = new System.Drawing.Size(260, 260);
        }
    }
}
