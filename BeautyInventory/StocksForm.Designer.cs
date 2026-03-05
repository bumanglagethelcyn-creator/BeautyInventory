namespace BeautyInventory
{
    partial class StocksForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StocksForm));
            this.dgvStocksPage = new System.Windows.Forms.DataGridView();
            this.btnDelete = new System.Windows.Forms.DataGridViewImageColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.numNewProductQty = new System.Windows.Forms.NumericUpDown();
            this.btnAddNewProduct = new System.Windows.Forms.Button();
            this.btnConfirmChanges = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtNewProductName = new System.Windows.Forms.TextBox();
            this.txtNewProductPrice = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnGoDashboard = new System.Windows.Forms.Button();
            this.btnGoSales = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStocksPage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewProductQty)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStocksPage
            // 
            this.dgvStocksPage.AllowUserToAddRows = false;
            this.dgvStocksPage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStocksPage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStocksPage.BackgroundColor = System.Drawing.Color.RosyBrown;
            this.dgvStocksPage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStocksPage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStocksPage.ColumnHeadersVisible = false;
            this.dgvStocksPage.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.btnDelete});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvStocksPage.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvStocksPage.Location = new System.Drawing.Point(194, 267);
            this.dgvStocksPage.Name = "dgvStocksPage";
            this.dgvStocksPage.RowTemplate.Height = 35;
            this.dgvStocksPage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStocksPage.Size = new System.Drawing.Size(965, 306);
            this.dgvStocksPage.TabIndex = 0;
            this.dgvStocksPage.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStocksPage_CellClick);
            this.dgvStocksPage.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStocksPage_CellContentClick);
            // 
            // btnDelete
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.NullValue = ((object)(resources.GetObject("dataGridViewCellStyle3.NullValue")));
            this.btnDelete.DefaultCellStyle = dataGridViewCellStyle3;
            this.btnDelete.HeaderText = "Column1";
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.Transparent;
            this.button1.Location = new System.Drawing.Point(375, 641);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(170, 34);
            this.button1.TabIndex = 1;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // numNewProductQty
            // 
            this.numNewProductQty.BackColor = System.Drawing.Color.LightPink;
            this.numNewProductQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numNewProductQty.Font = new System.Drawing.Font("Calisto MT", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numNewProductQty.Location = new System.Drawing.Point(1261, 126);
            this.numNewProductQty.Name = "numNewProductQty";
            this.numNewProductQty.Size = new System.Drawing.Size(50, 23);
            this.numNewProductQty.TabIndex = 2;
            this.numNewProductQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNewProductQty.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numNewProductQty_KeyDown);
            // 
            // btnAddNewProduct
            // 
            this.btnAddNewProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddNewProduct.BackColor = System.Drawing.Color.Transparent;
            this.btnAddNewProduct.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnAddNewProduct.FlatAppearance.BorderSize = 0;
            this.btnAddNewProduct.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAddNewProduct.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnAddNewProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewProduct.ForeColor = System.Drawing.Color.Transparent;
            this.btnAddNewProduct.Location = new System.Drawing.Point(559, 604);
            this.btnAddNewProduct.Name = "btnAddNewProduct";
            this.btnAddNewProduct.Size = new System.Drawing.Size(264, 34);
            this.btnAddNewProduct.TabIndex = 3;
            this.btnAddNewProduct.UseVisualStyleBackColor = false;
            this.btnAddNewProduct.Click += new System.EventHandler(this.btnAddNewProduct_Click_1);
            // 
            // btnConfirmChanges
            // 
            this.btnConfirmChanges.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirmChanges.BackColor = System.Drawing.Color.Transparent;
            this.btnConfirmChanges.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnConfirmChanges.FlatAppearance.BorderSize = 0;
            this.btnConfirmChanges.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnConfirmChanges.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnConfirmChanges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmChanges.ForeColor = System.Drawing.Color.Transparent;
            this.btnConfirmChanges.Location = new System.Drawing.Point(1018, 605);
            this.btnConfirmChanges.Name = "btnConfirmChanges";
            this.btnConfirmChanges.Size = new System.Drawing.Size(217, 29);
            this.btnConfirmChanges.TabIndex = 4;
            this.btnConfirmChanges.UseVisualStyleBackColor = false;
            this.btnConfirmChanges.Click += new System.EventHandler(this.btnConfirmChanges_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.Transparent;
            this.btnSave.Location = new System.Drawing.Point(122, 608);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(247, 26);
            this.btnSave.TabIndex = 5;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnAddStocks_Click_1);
            // 
            // btnLogOut
            // 
            this.btnLogOut.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogOut.BackColor = System.Drawing.Color.Transparent;
            this.btnLogOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnLogOut.FlatAppearance.BorderSize = 0;
            this.btnLogOut.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnLogOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOut.ForeColor = System.Drawing.Color.Transparent;
            this.btnLogOut.Location = new System.Drawing.Point(841, 633);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(159, 34);
            this.btnLogOut.TabIndex = 6;
            this.btnLogOut.TabStop = false;
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.Pink;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Calisto MT", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.SystemColors.InfoText;
            this.txtSearch.Location = new System.Drawing.Point(107, 107);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(239, 28);
            this.txtSearch.TabIndex = 7;
            this.txtSearch.Text = "        SEARCH";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            // 
            // txtNewProductName
            // 
            this.txtNewProductName.BackColor = System.Drawing.Color.LightPink;
            this.txtNewProductName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewProductName.Font = new System.Drawing.Font("Calisto MT", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewProductName.Location = new System.Drawing.Point(1016, 128);
            this.txtNewProductName.Name = "txtNewProductName";
            this.txtNewProductName.Size = new System.Drawing.Size(100, 23);
            this.txtNewProductName.TabIndex = 8;
            this.txtNewProductName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNewProductName_KeyDown);
            // 
            // txtNewProductPrice
            // 
            this.txtNewProductPrice.BackColor = System.Drawing.Color.LightPink;
            this.txtNewProductPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewProductPrice.Font = new System.Drawing.Font("Calisto MT", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewProductPrice.Location = new System.Drawing.Point(1144, 127);
            this.txtNewProductPrice.Name = "txtNewProductPrice";
            this.txtNewProductPrice.Size = new System.Drawing.Size(100, 23);
            this.txtNewProductPrice.TabIndex = 9;
            this.txtNewProductPrice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNewProductPrice_KeyDown);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MistyRose;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panel1.Location = new System.Drawing.Point(993, 110);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(356, 52);
            this.panel1.TabIndex = 10;
            // 
            // btnGoDashboard
            // 
            this.btnGoDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnGoDashboard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnGoDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoDashboard.Location = new System.Drawing.Point(630, 12);
            this.btnGoDashboard.Name = "btnGoDashboard";
            this.btnGoDashboard.Size = new System.Drawing.Size(207, 31);
            this.btnGoDashboard.TabIndex = 11;
            this.btnGoDashboard.Text = "button2";
            this.btnGoDashboard.UseVisualStyleBackColor = false;
            this.btnGoDashboard.Click += new System.EventHandler(this.btnGoDashboard_Click);
            // 
            // btnGoSales
            // 
            this.btnGoSales.BackColor = System.Drawing.Color.Transparent;
            this.btnGoSales.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnGoSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoSales.Location = new System.Drawing.Point(843, 12);
            this.btnGoSales.Name = "btnGoSales";
            this.btnGoSales.Size = new System.Drawing.Size(132, 31);
            this.btnGoSales.TabIndex = 12;
            this.btnGoSales.Text = "button3";
            this.btnGoSales.UseVisualStyleBackColor = false;
            this.btnGoSales.Click += new System.EventHandler(this.btnGoSales_Click);
            // 
            // StocksForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.btnGoSales);
            this.Controls.Add(this.btnGoDashboard);
            this.Controls.Add(this.txtNewProductPrice);
            this.Controls.Add(this.txtNewProductName);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnConfirmChanges);
            this.Controls.Add(this.btnAddNewProduct);
            this.Controls.Add(this.numNewProductQty);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgvStocksPage);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximumSize = new System.Drawing.Size(1386, 788);
            this.MinimumSize = new System.Drawing.Size(1364, 718);
            this.Name = "StocksForm";
            this.Text = "StockForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.StocksForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStocksPage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewProductQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvStocksPage;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.NumericUpDown numNewProductQty;
        private System.Windows.Forms.Button btnAddNewProduct;
        private System.Windows.Forms.Button btnConfirmChanges;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TextBox txtNewProductName;
        private System.Windows.Forms.TextBox txtNewProductPrice;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewImageColumn btnDelete;
        private System.Windows.Forms.Button btnGoDashboard;
        private System.Windows.Forms.Button btnGoSales;
    }
}