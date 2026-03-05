using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace BeautyInventory
{
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            
            // 1. I-generate ang data sa background pero huwag muna ipakita
            //if (OwnerInventory.mySalesHistory.Count == 0)
            {
           //     OwnerInventory.GenerateDummySales();
            }
            //dgvSales.AutoGenerateColumns = false;

            

            // 2. I-setup ang columns (ProductCode, Time, Cashier, Amount)
            dgvSales.Columns[0].DataPropertyName = "ProductCode";
            dgvSales.Columns[1].DataPropertyName = "DateSold";
            dgvSales.Columns[2].DataPropertyName = "CashierName";
            dgvSales.Columns[3].DataPropertyName = "TotalPrice";

            // 3. Idagdag ang Action button
            AddActionButton();

            // 4. Siguraduhing blangko ang DataSource sa simula
            dgvSales.DataSource = null;
            dgvSales.DataSource = OwnerInventory.mySalesHistory;

            dgvSales.DataSource = OwnerInventory.mySalesHistory.Where(s => s.DateSold.Month == 2).ToList();

            decimal totalRevenue = OwnerInventory.mySalesHistory
                .Where(s => s.DateSold.Month == 2)
                .Sum(s => s.TotalPrice);

            lblTotalRevenue.Text = "P " + totalRevenue.ToString("N2"); // Siguraduhing may label ka na 'lblTotalRevenue'
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Babalik sa Dashboard
            OwnerInventory dashboard = new OwnerInventory();
            dashboard.Show();
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            dgvSales.ClearSelection();
        }

        private void btnGoDashboard_Click(object sender, EventArgs e)
        {
            new OwnerInventory().Show();
            this.Hide();
        }

        private void btnGoStocks_Click(object sender, EventArgs e)
        {
            new StocksForm().Show();
            this.Hide();
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            // 1. Kunin ang sales record base sa napiling dates
            var filteredSales = OwnerInventory.mySalesHistory
                .Where(s => s.DateSold.Date >= dtpFrom.Value.Date &&
                            s.DateSold.Date <= dtpTo.Value.Date)
                .ToList();

            // 2. Ipakita ang resulta sa dgvSales
            dgvSales.DataSource = null;
            dgvSales.DataSource = filteredSales;

            // 3. I-format ang itsura ng columns
            if (dgvSales.Columns.Count > 0)
            {
                dgvSales.Columns[1].DefaultCellStyle.Format = "hh:mm tt"; // Time format
                dgvSales.Columns[3].DefaultCellStyle.Format = "N2";       // Amount format
            }

            // 4. I-update ang Total Revenue label sa taas
            decimal total = filteredSales.Sum(s => s.TotalPrice);
            lblTotalRevenue.Text = "P " + total.ToString("N2");
        }

        private void dgvSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // I-check kung ang pinindot ay ang 'btnDetails' column
            if (e.ColumnIndex == dgvSales.Columns["btnDetails"].Index && e.RowIndex >= 0)
            {
                // Kunin ang data ng napiling record
                var sale = (SalesRecord)dgvSales.Rows[e.RowIndex].DataBoundItem;

                // Ipakita ang detalye kasama ang Quantity
                MessageBox.Show(
                    $"--- SALES TRANSACTION ---\n\n" +
                    $"Product Code: {sale.ProductCode}\n" +
                    $"Product Name: {sale.ProductName}\n" +
                    $"Quantity Sold: {sale.Quantity} pcs\n" + // <--- ITO ANG DINAGDAG NATIN
                    $"Total Amount: P {sale.TotalPrice:N2}\n" +
                    $"Payment Method: {sale.PaymentMethod}\n" +
                    $"Date & Time: {sale.DateSold:MM/dd/yyyy hh:mm tt}",
                    "Transaction Info",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void AddActionButton()
        {
            if (!dgvSales.Columns.Contains("btnDetails"))
            {
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                btn.HeaderText = "ACTION";
                btn.Text = "View Details";
                btn.Name = "btnDetails"; // Ito ang "ID" ng column mo
                btn.UseColumnTextForButtonValue = true;
                dgvSales.Columns.Add(btn);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new Form1().Show(); this.Hide();
        }


    }

      // Burahin muna natin ang search function code kung nag-e-error ang pangalan ng textbox mo
    
}
