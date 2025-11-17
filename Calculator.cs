using System;
using System.Windows.Forms;

namespace INVOICEMANAGEMENT
{
    public partial class Calculator : Form
    {
        double value = 0;
        string operation = "";
        bool operationPressed = false;
        double memory = 0;

        public Calculator()
        {
            InitializeComponent();
        }

        private void Number_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || operationPressed)
                textBox1.Clear();

            operationPressed = false;
            Button b = (Button)sender;
            textBox1.Text += b.Text;
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            operation = b.Text;
            value = double.Parse(textBox1.Text);
            operationPressed = true;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            double input = double.Parse(textBox1.Text);

            switch (operation)
            {
                case "+": textBox1.Text = (value + input).ToString(); break;
                case "-": textBox1.Text = (value - input).ToString(); break;
                case "*": textBox1.Text = (value * input).ToString(); break;
                case "/":
                    if (input == 0)
                        MessageBox.Show("Cannot divide by zero");
                    else
                        textBox1.Text = (value / input).ToString();
                    break;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            value = 0;
            operation = "";
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains("."))
                textBox1.Text += ".";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 1)
                textBox1.Text = textBox1.Text[..^1];
            else
                textBox1.Text = "0";
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double input))
                textBox1.Text = (input / 100).ToString();
        }

        // ★ TAX FUNCTION — FIXED ★
        private void btnTax_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out double price))
            {
                MessageBox.Show("Enter a valid price first.");
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter tax rate (%)", "Tax Rate", "18");

            if (!double.TryParse(input, out double taxRate))
            {
                MessageBox.Show("Invalid tax rate.");
                return;
            }

            double taxAmount = price * taxRate / 100;
            double total = price + taxAmount;

            MessageBox.Show($"Tax: {taxAmount}\nTotal: {total}", "Tax Result");

            textBox1.Text = total.ToString();
        }

        private void btnMPlus_Click(object sender, EventArgs e)
        {
            memory += double.Parse(textBox1.Text);
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            textBox1.Text = memory.ToString();
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            memory = 0;
        }
    }
}
