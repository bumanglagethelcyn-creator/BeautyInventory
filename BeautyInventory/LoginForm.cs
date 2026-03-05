using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautyInventory
{
    public partial class LoginForm : Form
    {
        int attempts = 0;
        int secondsLeft = 60;

        public string SelectedRole = "";

        public static class CurrentUser
        {
            public static string Name = ""; // Dito natatabi kung 'Admin' o 'Staff'
        }

        public LoginForm()
        {
            InitializeComponent();
        }

        // The Hashing Security Logic
        private string ComputeHash(string input)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Must use 'input' here to match the parameter above
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2")); // Use "x2" for lowercase hex
                }
                return builder.ToString();
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string userHash = ComputeHash(txtPassword.Text.Trim());
            string adminHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9"; // admin123
            string staffHash = "10176e7b7b24d317acfcf8d2064cfd2f24e154f7b5a96603077d5ef813d6a6b6"; // staff123

            bool isOwner = (SelectedRole == "Owner" && userHash == adminHash);
            bool isStaff = (SelectedRole == "Staff" && userHash == staffHash);

            if (isOwner)
            {
                attempts = 0; // I-reset ang count kapag tama ang login
                CurrentUser.Name = "Admin";
                new OwnerInventory().Show();
                this.Hide();
            }
            else if (isStaff)
            {
                attempts = 0; // I-reset ang count
                CurrentUser.Name = "Staff";
                new StaffSales().Show();
                this.Hide();
            }
            else
            {
                // DITO NATIN GAGAMITIN ANG ATTEMPTS PARA MAWALA ANG WARNING
                attempts++;
                int remaining = 4 - attempts;

                if (attempts >= 4)
                {
                    MessageBox.Show("Too many failed attempts! Closing application for security.");
                    Application.Exit(); // I-la-lock out ang user pagkatapos ng 3 tries
                }
                else
                {
                    lblError.Text = $"Invalid password! {remaining} attempts left.";
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Form1 back = new Form1();
            back.Show();
            this.Close();
        }

    

        private void lockoutTimer_Tick(object sender, EventArgs e)
        {
            if (secondsLeft > 0)
            {
                secondsLeft--;
                lblError.Text = $"System Locked. Try again in {secondsLeft}s";
            }
            else
            {
                lockoutTimer.Stop();
                txtPassword.Enabled = true;
                btnLogin.Enabled = true;
                lblError.Text = "Please login again.";
                //attempts = 0; // Reset your counter so they get 3 more tries
            }
        }

        private void picEye_Click(object sender, EventArgs e)
        {
            // Kung ang password ay kasalukuyang nakatago (true)
            if (txtPassword.UseSystemPasswordChar == true)
            {
                // Ipakita ang password (see)
                txtPassword.UseSystemPasswordChar = false;
                // Optional: Palitan ang image ng icon kung may "eye-open" ka
                // picEye.Image = Properties.Resources.eye_open;
            }
            else
            {
                // Itago ulit ang password (unsee)
                txtPassword.UseSystemPasswordChar = true;
                // Optional: picEye.Image = Properties.Resources.eye_closed;
            }
        }
    }
}
