using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BeautyInventory.OwnerInventory;

namespace BeautyInventory
{
    public partial class StocksForm : Form
    {
        string currentEditingCode = "";
        public StocksForm()
        {
            InitializeComponent();
        }

        private void StocksForm_Load(object sender, EventArgs e)
        {
            // Bilis Trick: Idagdag mo itong DoubleBuffered sa pinakataas ng Load
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null, dgvStocksPage, new object[] { true });

            dgvStocksPage.DataSource = null;
            dgvStocksPage.DataSource = OwnerInventory.myProducts;

            // Panatilihin itong mga dati mong code para sa pwesto ng columns
            dgvStocksPage.Columns["ProductCode"].DisplayIndex = 0;
            dgvStocksPage.Columns["Name"].DisplayIndex = 1;
            dgvStocksPage.Columns["Stocks"].DisplayIndex = 2;
            dgvStocksPage.Columns["Price"].DisplayIndex = 3;

            if (dgvStocksPage.Columns["Status"] != null)
                dgvStocksPage.Columns["Status"].Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OwnerInventory dashboard = new OwnerInventory();
            dashboard.Show();
            this.Close();
        }

        private void btnAddStocks_Click(object sender, EventArgs e)
        {
            if (dgvStocksPage.CurrentRow != null)
            {
                // 1. Kunin ang napiling produkto sa table
                var selectedProduct = (Product)dgvStocksPage.CurrentRow.DataBoundItem;

                // 2. Kunin ang bilang mula sa NumericUpDown
                int amountToAdd = (int)numNewProductQty.Value;

                // 3. Dagdagan ang stocks
                selectedProduct.Stocks += amountToAdd;

                // 4. I-refresh ang table para makita agad ang bagong bilang
                dgvStocksPage.DataSource = null;
                dgvStocksPage.DataSource = OwnerInventory.myProducts;

                MessageBox.Show($"Added {amountToAdd} to {selectedProduct.Name} stocks!");
            }
            else
            {
                MessageBox.Show("Please select a product from the table first.");
            }
        }


        private void btnAddNewProduct_Click_1(object sender, EventArgs e)
        {
            currentEditingCode = ""; // Importante ito para maging "Add New" mode tayo
            txtNewProductName.Clear();
            txtNewProductPrice.Clear();
            numNewProductQty.Value = 0;
            txtNewProductName.Focus();
            MessageBox.Show("Ready to add new product. Please fill up the details.");
        }

        private void btnAddStocks_Click_1(object sender, EventArgs e)
        {
            // Logic para i-save ang stocks (e.g., sa listahan o database)
            MessageBox.Show("Stock updated successfully!");

            // HUWAG maglagay ng this.Close() o this.Hide() dito para manatili sa StockForm
        }

        private void dgvStocksPage_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Siguraduhin na may napiling row
            {
                var selectedProduct = (BeautyInventory.Product)dgvStocksPage.Rows[e.RowIndex].DataBoundItem;

                if (selectedProduct != null)
                {
                    // Automatic na lalabas sa elements
                    txtNewProductName.Text = selectedProduct.Name;
                    txtNewProductPrice.Text = selectedProduct.Price.ToString();
                    numNewProductQty.Value = selectedProduct.Stocks;

                    currentEditingCode = selectedProduct.ProductCode; // Para alam ng Confirm button kung ano ang i-u-update
                }
            }
        }


        private void btnConfirmChanges_Click(object sender, EventArgs e)
        {
            // 1. Hanapin kung may existing product gamit ang currentEditingCode
            var productToUpdate = OwnerInventory.myProducts.FirstOrDefault(p => p.ProductCode == currentEditingCode);

            if (productToUpdate != null)
            {
                // EDIT/UPDATE MODE: Dito matatama yung maling details
                productToUpdate.Name = txtNewProductName.Text;
                productToUpdate.Price = decimal.Parse(txtNewProductPrice.Text);
                productToUpdate.Stocks = (int)numNewProductQty.Value;
                MessageBox.Show("Product details updated successfully!");
            }
            else
            {
                // ADD NEW MODE: Gagawa ng bagong entry
                var newProduct = new Product
                {
                    // Format na "COS-00X" base sa count
                    ProductCode = "COS-" + (OwnerInventory.myProducts.Count + 1).ToString("D3"),
                    Name = txtNewProductName.Text,
                    Price = decimal.Parse(txtNewProductPrice.Text),
                    Stocks = (int)numNewProductQty.Value
                };

                OwnerInventory.myProducts.Add(newProduct);
                MessageBox.Show("New product has been added to inventory!");
            }

            // 2. Refresh ang UI
            RefreshTableOrder();
            UpdateDashboardAlerts();

            // 3. AUTO-FOCUS SA BAGONG ROW (Ito ang hinahanap mo)
            if (dgvStocksPage.Rows.Count > 0)
            {
                int lastRowIndex = dgvStocksPage.Rows.Count - 1; // Kunin ang index ng pinakababa

                dgvStocksPage.ClearSelection(); // Alisin ang lumang highlight
                dgvStocksPage.Rows[lastRowIndex].Selected = true; // I-highlight ang bago

                // I-scroll ang table para siguradong makikita yung bagong row
                dgvStocksPage.FirstDisplayedScrollingRowIndex = lastRowIndex;
            }

            // 4. Linisin ang inputs para sa susunod na entry
            currentEditingCode = "";
            txtNewProductName.Clear();
            txtNewProductPrice.Clear();
            numNewProductQty.Value = 0;
            txtNewProductName.Focus(); // Balik cursor sa Name box
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            // 1. Magpakita ng confirmation para iwas aksidenteng click sa TV
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 2. I-open ang Main Menu / Login Form
                // Palitan ang 'LoginForm' kung iba ang pangalan ng main menu mo
                new Form1().Show(); this.Hide();

                // 3. Isara ang kasalukuyang window
                this.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Convert input to lowercase for better matching on your Samsung TV
            string searchText = txtSearch.Text.ToLower();

            // Filter the shared product list
            var filteredList = OwnerInventory.myProducts
                .Where(p => p.Name.ToLower().Contains(searchText))
                .ToList();

            // Refresh the table with the filtered results
            dgvStocksPage.DataSource = null;
            dgvStocksPage.DataSource = filteredList;
        }
       

        private void RefreshTableOrder()
        {
            // Siguraduhing may data bago i-set ang order
            dgvStocksPage.DataSource = null;
            dgvStocksPage.DataSource = BeautyInventory.OwnerInventory.myProducts;

            // I-lock ang pwesto ng bawat column para sa Samsung TV layout
            dgvStocksPage.Columns["ProductCode"].DisplayIndex = 0;
            dgvStocksPage.Columns["Name"].DisplayIndex = 1;
            dgvStocksPage.Columns["Stocks"].DisplayIndex = 2; // Quantity
            dgvStocksPage.Columns["Price"].DisplayIndex = 3;

            // Itago ang Status
            if (dgvStocksPage.Columns["Status"] != null)
                dgvStocksPage.Columns["Status"].Visible = false;

            // Siguraduhing puno ang table sa screen
            dgvStocksPage.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void UpdateDashboardAlerts()
        {
            // 1. Bilangin kung ilang products ang 15 pababa ang stocks
            int lowStockCount = OwnerInventory.myProducts.Count(p => p.Stocks <= 15);

            // 2. I-update ang Dashboard (Halimbawa, kung may label ka sa Dashboard Form)
            // Note: Siguraduhing ang logic na ito ay tumutugma sa kung paano mo tinatawag ang Dashboard data
            Console.WriteLine($"Dashboard Updated: {lowStockCount} items are low on stock.");
        }

        

        private void btnGoDashboard_Click(object sender, EventArgs e)
        {
            OwnerInventory dashboard = new OwnerInventory();
            dashboard.Show();
            this.Hide(); // Itatago ang kasalukuyang form
        }

        private void btnGoSales_Click(object sender, EventArgs e)
        {
            SalesForm sales = new SalesForm();
            sales.Show();
            this.Hide(); // Itatago ang Dashboard o Stocks
        }

        // Mula Name papuntang Price
        private void txtNewProductName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtNewProductPrice.Focus();
                e.SuppressKeyPress = true; // Para mawala ang "ding" sound
            }
        }

        // Mula Price papuntang Quantity
        private void txtNewProductPrice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                numNewProductQty.Focus();
                e.SuppressKeyPress = true;
            }
        }

        // Mula Quantity, automatic na pindot sa Confirm
        private void numNewProductQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnConfirmChanges_Click(sender, e); // Itatawag ang confirm button logic
                e.SuppressKeyPress = true;
            }
        }

        private void dgvStocksPage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Siguraduhin na valid na row ang pinindot (hindi header)
            if (e.RowIndex >= 0)
            {
                // 2. Kunin ang product object mula sa pinindot na row
                var selectedProduct = (BeautyInventory.Product)dgvStocksPage.Rows[e.RowIndex].DataBoundItem;

                if (selectedProduct != null)
                {
                    // 3. Ipakita agad sa TextBoxes ang details
                    txtNewProductName.Text = selectedProduct.Name;
                    txtNewProductPrice.Text = selectedProduct.Price.ToString();
                    numNewProductQty.Value = selectedProduct.Stocks;

                    // I-store ang code sa variable para sa 'Confirm' button
                    currentEditingCode = selectedProduct.ProductCode;

                    // Ilipat ang focus sa Quantity para mabilis mag-edit
                    numNewProductQty.Focus();
                }
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }
    }
    

}
