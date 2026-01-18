using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Air_Ticket_Management___
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void registerbtn_Click(object sender, EventArgs e)
        {
            // Get user input
            string fullname = nameField.Text.Trim();
            string username = usernameField.Text.Trim();
            string password = passwordField.Text.Trim();
            string email = emailField.Text.Trim();
            string nationality = nationalitycombo.SelectedItem?.ToString().Trim();
            string role = "User"; // default role for registration

            // Basic validation
            if (string.IsNullOrEmpty(fullname) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(nationality))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Create instance of your DataAccess class
                DataAccess dataAccess = new DataAccess();

                // Insert user into database
                int result = dataAccess.InsertUser(username, password, fullname, email, nationality, role);

                if (result > 0)
                {
                    MessageBox.Show("Registration successful!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    LoginPage Open = new LoginPage();
                    Open.Show();

                }
                else
                {
                    MessageBox.Show("Registration failed. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loginLabel_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginPage Open = new LoginPage();
            Open.Show();
        }
    }
}
