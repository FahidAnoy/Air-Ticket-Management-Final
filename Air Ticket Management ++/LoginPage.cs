using Air_Ticket_Management___;
using Microsoft.VisualBasic.ApplicationServices;

namespace Air_Ticket_Management___
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string username = usernameField.Text.Trim();
            string password = passwordField.Text.Trim();
            string role;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Create instance of DataAccess
                DataAccess dataAccess = new DataAccess();

                bool isValid = dataAccess.ValidateUser(username, password, out role);

                if (isValid)
                {
                    // Users.username = username;
                    //  Users.Role = role;

                    this.Hide();

                    if (role == "Admin")
                    {
                        Admin_Dashboard Dashboard = new Admin_Dashboard();
                        Dashboard.Show();
                    }
                    else if (role == "User")
                    {
                        User_Dashboard Dashboard = new User_Dashboard();
                        Dashboard.Show();
                    }

                }
                else
                {
                    MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during login:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void signupLabel_Click(object sender, EventArgs e)
        {
            this.Hide();
            Registration Open = new Registration();
            Open.Show();
        }
    }
}
