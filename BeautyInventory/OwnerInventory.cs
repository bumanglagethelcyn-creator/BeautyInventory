using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BeautyInventory
{
    public partial class OwnerInventory : Form
    {
        // 1. IBALIK ANG 10 PRODUCTS
        public static List<Product> myProducts = new List<Product>
        {
            new Product { ProductCode = "COS-001", Name = "Eyebrow pencil", Stocks = 20, Price = 50,  },
            new Product { ProductCode = "COS-002", Name = "Lip Matte Tint", Stocks = 4, Price = 290,  },
            new Product { ProductCode = "COS-003", Name = "Foundation", Stocks = 15, Price = 450,  },
            new Product { ProductCode = "COS-004", Name = "Blush On", Stocks = 2, Price = 150,  },
            new Product { ProductCode = "COS-005", Name = "Mascara", Stocks = 12, Price = 300,  },
            new Product { ProductCode = "COS-006", Name = "Eyeliner", Stocks = 5, Price = 180, },
            new Product { ProductCode = "COS-007", Name = "Setting Spray", Stocks = 25, Price = 550,  },
            new Product { ProductCode = "COS-008", Name = "Concealer", Stocks = 10, Price = 350,  },
            new Product { ProductCode = "COS-009", Name = "Lip Gloss", Stocks = 3, Price = 200, },
            new Product { ProductCode = "COS-010", Name = "Eyeshadow Palette", Stocks = 8, Price = 650,  }
        };

        public static List<SalesRecord> mySalesHistory = new List<SalesRecord>();
        

        public OwnerInventory()
        {
            InitializeComponent();
            UpdateDashboard();// Para may laman ang charts
        }

        private void OwnerInventory_Load(object sender, EventArgs e)
        {
            dgvStocks.AutoGenerateColumns = false;
            dgvStocks.Columns.Clear();

            // 1. Bilangin ang products na 10 o mas mababa na lang ang stocks
            int lowStockCount = myProducts.Count(p => p.Stocks <= 10);

            // 2. Ipakita ang numero sa label
            lblLowStock.Text = lowStockCount.ToString();

            // Sabihin natin sa computer: "Bilangin mo lang ang mga produkto na HINDI zero ang stock"
            int pruductsInStockCount = OwnerInventory.myProducts.Count(p => p.Stocks > 0);

            // Ipakita ang result sa box (gamitin mo yung pangalan sa Step 1)
            lblTotalProducts.Text = pruductsInStockCount.ToString();

            // Siguraduhin na ang 'Name' (yung pangalawa) ay "Status"
            dgvStocks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Product", Name = "Product" });
            dgvStocks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Stocks", HeaderText = "Stocks", Name = "Stocks" });

            // ITO ANG PINAKAMAHALAGA: Dapat ang Name ay "Status"
            dgvStocks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Status", Name = "Status" });

            dgvStocks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductCode", HeaderText = "Code", Name = "Code" });

            UpdateDashboard();
        }

        private void ApplyRowColoring()
        {
            foreach (DataGridViewRow row in dgvStocks.Rows)
            {
                // I-check muna kung existing ang "Status" cell para hindi mag-crash
                if (row.Cells["Status"] != null && row.Cells["Status"].Value != null)
                {
                    if (row.Cells["Status"].Value.ToString() == "LOW STOCK")
                    {
                        row.Cells["Status"].Style.ForeColor = Color.Red;
                    }
                    else
                    {
                        row.Cells["Status"].Style.ForeColor = Color.Black;
                    }
                }
            }
        }

        // 2. IBALIK ANG DASHBOARD DATA (Total Sales, Stocks, etc.)
        public void UpdateDashboard()
        {
            dgvStocks.DataSource = null;
            dgvStocks.DataSource = myProducts;

            // B. MONTHLY SALES (Dapat dynamic para sa kasalukuyang buwan)
            decimal salesCurrentMonth = mySalesHistory
                .Where(s => s.DateSold.Month == DateTime.Now.Month && s.DateSold.Year == DateTime.Now.Year)
                .Sum(s => s.TotalPrice);
            lblMonthlySales.Text = "P " + salesCurrentMonth.ToString("N2");

            // C. TOTAL SALES TODAY (March 2, 2026)
            decimal salesToday = mySalesHistory
                .Where(s => s.DateSold.Date == DateTime.Now.Date)
                .Sum(s => s.TotalPrice);
            lblTotalSales.Text = "P " + salesToday.ToString("N2");

            // D. NUMBER OF SALES (Bilangin ang transactions ngayong araw)
            int countToday = mySalesHistory.Count(s => s.DateSold.Date == DateTime.Now.Date);
            lblTotalSales.Text = countToday.ToString(); // Siguraduhing may label ka na ganito ang pangalan

            UpdateCharts();
            ApplyRowColoring();
        }


        // 2. ITO ANG MAG-AAYOS NG CHARTS (MONTHLY AT PERFORMANCE)
        private void UpdateCharts()
        {
            // LINE CHART para sa Monthly Sales Report
            chartMonthly.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            chartMonthly.Series["Series1"].Points.Clear();
            var monthlyData = mySalesHistory.GroupBy(s => s.DateSold.Date)
                                            .Select(g => new { Day = g.Key, Total = g.Sum(x => x.TotalPrice) });
            foreach (var d in monthlyData) chartMonthly.Series["Series1"].Points.AddXY(d.Day.ToString("MM/dd"), d.Total);

            // BAR CHART para sa Sales Performance
            chartPerformance.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chartPerformance.Series["Series1"].Points.Clear();
            var performanceData = mySalesHistory.GroupBy(s => s.ProductName)
                                                .Select(g => new { Name = g.Key, Total = g.Sum(x => x.TotalPrice) });
            foreach (var p in performanceData) chartPerformance.Series["Series1"].Points.AddXY(p.Name, p.Total);
        }

        // 3. ITO ANG MAGKUKULAY NG PULA SA MGA LOW STOCK
       
        // <--- SIGURADUHING MAY CURLY BRACE DITO BAGO ANG SUSUNOD NA CLASS


        // 3. IBALIK ANG KULAY PULA SA LOW STOCK
        private void dgvStocks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvStocks.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                if (e.Value.ToString() == "LOW STOCK")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgvStocks.Font, FontStyle.Bold);
                }
            }
        }

        



        public static void GenerateDummySales()
        {
            mySalesHistory.Clear();
            Random rng = new Random();
            DateTime startDate = new DateTime(2026, 1, 1);
            DateTime endDate = new DateTime(2026, 2, 28);

            // Gagawa tayo ng loop para sa bawat araw
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                int salesToday = rng.Next(2, 5); // 2-5 sales kada araw
                for (int i = 0; i < salesToday; i++)
                {
                    var prod = myProducts[rng.Next(myProducts.Count)];
                    int qty = rng.Next(1, 3);
                    mySalesHistory.Add(new SalesRecord
                    {
                        ID = mySalesHistory.Count + 1, // Para may ID na lilitaw
                        ProductCode = prod.ProductCode,
                        ProductName = prod.Name,
                        Quantity = qty,
                        TotalPrice = prod.Price * qty,
                        DateSold = date.AddHours(rng.Next(9, 18)), // Random time (9am-6pm)
                        PaymentMethod = rng.Next(0, 2) == 0 ? "Cash" : "GCash", // Payment details
                        CashierName = "Admin"
                    });
                }
            }
        }



        // Navigation Buttons
        private void btnStocks_Click(object sender, EventArgs e) { new StocksForm().Show(); this.Hide(); }
        private void btnSales_Click(object sender, EventArgs e) { new SalesForm().Show(); this.Hide(); }
        private void button1_Click(object sender, EventArgs e) { new Form1().Show(); this.Hide(); }

        private void OwnerInventory_Activated(object sender, EventArgs e) { UpdateDashboard(); }

        private void dgvStocks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    // 4. SHARED CLASSES (SA LABAS NG FORM CLASS)
    public class Product
    {
        public string ProductCode { get; set; }
        public string Name { get; set; }
        public int Stocks { get; set; }
        public decimal Price { get; set; }

        // Read-only logic: Ito ang dahilan kung bakit automatic ang "LOW STOCK"
        public string Status => Stocks <= 10 ? "LOW STOCK" : "STABLE";
    }

    public class SalesRecord
    {
        
        
            public int ID { get; set; } // Mahalaga para sa ID column
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public string CashierName { get; set; }
            public int Quantity { get; set; }
            public decimal TotalPrice { get; set; }
            public DateTime DateSold { get; set; }
            public string PaymentMethod { get; set; } // Para sa details
        
    }
}