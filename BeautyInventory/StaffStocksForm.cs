using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautyInventory
{
    public partial class StaffStocksForm : Form
    {
        public StaffStocksForm()
        {
            InitializeComponent();
        }

        private void StaffStocksForm_Load(object sender, EventArgs e)
        {
            // 1. I-bind muna ang data
            dgvStaffInventory.DataSource = OwnerInventory.myProducts;

            // 2. Siguraduhing tama ang spelling ng bawat column
            dgvStaffInventory.Columns["ProductCode"].DisplayIndex = 0;
            dgvStaffInventory.Columns["Name"].DisplayIndex = 1;
            dgvStaffInventory.Columns["Stocks"].DisplayIndex = 2; // Dapat 'Stocks', hindi 'Stock'
            dgvStaffInventory.Columns["Price"].DisplayIndex = 3;

            // 3. Itago ang Status column
            if (dgvStaffInventory.Columns["Status"] != null)
            {
                dgvStaffInventory.Columns["Status"].Visible = false;
            }

            // 4. I-fill ang dgv sa background
            dgvStaffInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; ;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // Isasara lang ito para bumalik sa main StaffForm
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();

            // Sasalain ang master list base sa Name o Code
            var filtered = OwnerInventory.myProducts
                .Where(p => p.Name.ToLower().Contains(searchText) ||
                            p.ProductCode.ToLower().Contains(searchText))
                .ToList();

            // I-refresh ang display
            dgvStaffInventory.DataSource = null;
            dgvStaffInventory.DataSource = filtered;

            // IMPORTANT: Pagkatapos i-null ang datasource, kailangan i-re-apply ang DisplayIndex
            // o kaya naman ay i-set ang AutoGenerateColumns = false sa Load event
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            // Bubuksan uli ang StaffSales form
            StaffSales sales = new StaffSales();
            sales.Show();

            // Isasara ang kasalukuyang StaffStockForm
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Siguraduhing tama ang pangalan ng iyong Sales form
            StaffSales salesForm = new StaffSales();
            salesForm.Show();
            this.Hide();
        }

        private void dgvStaffInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
