using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BeautyInventory.LoginForm;
using static BeautyInventory.OwnerInventory;

namespace BeautyInventory
{
    public partial class StaffSales : Form
    {
        //decimal currentTotal = 0;
        //int attempts = 0;

        public StaffSales()
        {
            InitializeComponent();
        }

        private void txtScanID_TextChanged(object sender, EventArgs e)
        {
            // Hanapin ang product sa global list ng Owner
            var product = OwnerInventory.myProducts.FirstOrDefault(p => p.ProductCode == txtScanID.Text);

            if (product != null)
            {
                // Kung nahanap, i-fill ang boxes
                txtProductName.Text = product.Name;
                txtUnitPrice.Text = product.Price.ToString();

                // Compute agad ng total (Price * 1 qty)
                decimal total = product.Price * numQuantity.Value;
                lblTotal.Text = "TOTAL: ₱" + total.ToString("N2");
            }
            else
            {
                // Linisin kung mali ang ID
                txtProductName.Clear();
                txtUnitPrice.Clear();
                lblTotal.Text = "TOTAL: ₱0.00";
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            // 1. HANAPIN ANG ITEM SA MASTER LIST
            var item = OwnerInventory.myProducts.FirstOrDefault(p => p.ProductCode == txtScanID.Text);

            if (item != null)
            {
                int qtyToBuy = (int)numQuantity.Value;

                if (item.Stocks >= qtyToBuy)
                {
                    // 2. BAWASAN ANG STOCKS SA MASTER LIST
                    item.Stocks -= qtyToBuy;

                    // 3. I-SAVE ANG BENTA SA HISTORY (Ngayong March 2)
                    OwnerInventory.mySalesHistory.Add(new SalesRecord
                    {
                        ID = OwnerInventory.mySalesHistory.Count + 1,
                        ProductCode = item.ProductCode,
                        ProductName = item.Name,
                        CashierName = "Staff",
                        Quantity = qtyToBuy,
                        TotalPrice = item.Price * qtyToBuy,
                        DateSold = DateTime.Today, // Stamp: March 2, 2026
                        PaymentMethod = "Cash"
                    });

                    // 4. REAL-TIME REFRESH NG DASHBOARD
                    // Inalis natin ang redundant na 'adminDashboard' at 'frm' para iwas error
                    if (Application.OpenForms["OwnerInventory"] is OwnerInventory dashboard)
                    {
                        dashboard.UpdateDashboard(); // Dito magbabago ang P 0.00
                    }

                    // 5. I-CLEAR ANG INPUTS
                    txtScanID.Clear();
                    numQuantity.Value = 1;
                    MessageBox.Show("Transaction Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Inadequate stocks!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Product not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // Helper function para malinis ang UI pagkatapos ng benta
        private void ClearFields()
        {
            txtScanID.Clear();
            txtProductName.Clear();
            txtUnitPrice.Clear();
            numQuantity.Value = 1;
            lblTotal.Text = "0.00";
            txtScanID.Focus();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Magtanong muna para hindi aksidenteng ma-close
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 1. Ipakita muli ang Login Form
                new Form1().Show(); this.Hide();

                // 2. I-close ang kasalukuyang Staff Form
                this.Close();
            }
        }

        private void btnStocksTab_Click(object sender, EventArgs e)
        {
            // Bubuksan ang bagong form na ginawa natin
            StaffStocksForm stocksView = new StaffStocksForm();
            stocksView.ShowDialog(); // ShowDialog para hindi pwedeng pindutin ang cashier hangga't hindi binabalikan
        }

        private void StaffSales_Load(object sender, EventArgs e)
        {
            cmbPayment.Items.Add("Cash");
            cmbPayment.Items.Add("GCash");
            cmbPayment.Items.Add("Maya");
            cmbPayment.SelectedIndex = 0; // Default ay 'Cash'
        }

        private void numQuantity_ValueChanged(object sender, EventArgs e)
        {
            // Kunin ang presyo mula sa textbox at quantity mula sa updown control
            decimal price = 0;
            if (decimal.TryParse(txtUnitPrice.Text.Replace("₱", ""), out price))
            {
                int qty = (int)numQuantity.Value;
                decimal total = price * qty;

                // I-update ang label sa ibaba (halimbawa lblTotal)
                lblTotal.Text = "₱" + total.ToString("N2");
            }
        }
    }
}
