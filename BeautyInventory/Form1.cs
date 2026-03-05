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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.SelectedRole = "Owner"; // Tell the login form we are the Owner
            login.Show();
            this.Hide();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.SelectedRole = "Staff"; // Tell the login form we are the Staff
            login.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
