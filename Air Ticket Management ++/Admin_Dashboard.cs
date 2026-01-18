using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Air_Ticket_Management___
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();
        }

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginPage Open = new LoginPage();
            Open.Show();
        }

        private void Admin_Dashboard_Load(object sender, EventArgs e)
        {
            flightPanel.Visible = false;
        }

        private void flightManagementbtn_Click(object sender, EventArgs e)
        {
            flightPanel.Visible = true;

        }
    }
}
