using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace INVOICEMANAGEMENT
{
    public partial class Form1 : Form
    {
        // Invoice class
        public class Invoice
        {
            public string ClientId { get; set; }
            public string ClientName { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public string Product { get; set; }
            public decimal Price { get; set; }
            public decimal Tax { get; set; }
            public decimal Total { get; set; }
            public DateTime DateCreated { get; set; }
        }

        private readonly List<Invoice> invoices = new List<Invoice>();

        public Form1()
        {
            InitializeComponent();
            dateTimePicker1.Value = DateTime.Now;
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Client ID", DataPropertyName = "ClientId" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Client Name", DataPropertyName = "ClientName" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Phone", DataPropertyName = "Phone" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Address", DataPropertyName = "Address" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Product", DataPropertyName = "Product" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "Price" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tax", DataPropertyName = "Tax" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Total" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date Created", DataPropertyName = "DateCreated" });

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = invoices;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtprice.Text, out decimal price) ||
                !decimal.TryParse(txttax.Text, out decimal tax))
            {
                MessageBox.Show("Invalid numeric values");
                return;
            }

            decimal total = price + tax;
            txttotal.Text = total.ToString();

            invoices.Add(new Invoice
            {
                ClientId = txtclientId.Text,
                ClientName = txtclientName.Text,
                Phone = txtphone.Text,
                Address = txtaddress.Text,
                Product = txtproduct.Text,
                Price = price,
                Tax = tax,
                Total = total,
                DateCreated = dateTimePicker1.Value
            });

            RefreshGrid();
            ClearInputs();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow is null)
            {
                MessageBox.Show("❗ Please select a row to delete.");
                return;
            }

            if (dataGridView1.CurrentRow.DataBoundItem is Invoice selected)
            {
                var confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    invoices.Remove(selected);
                    RefreshGrid();
                    ClearInputs();
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtclientId.Clear();
            txtclientName.Clear();
            txtphone.Clear();
            txtaddress.Clear();
            txtproduct.Clear();
            txtprice.Clear();
            txttax.Clear();
            txttotal.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }

        // Calculator Button
        private void button1_Click(object sender, EventArgs e)
        {
            Calculator calc = new Calculator();
            calc.Show();
        }
    }
}
