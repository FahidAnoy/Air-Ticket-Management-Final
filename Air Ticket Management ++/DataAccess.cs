using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace Air_Ticket_Management___
{
    internal class DataAccess
    {
        private SqlConnection sqlcon;
        public SqlConnection Sqlcon
        {
            get { return this.sqlcon; }
            set { this.sqlcon = value; }
        }

        private SqlCommand sqlcom;
        public SqlCommand Sqlcom
        {
            get { return this.sqlcom; }
            set { this.sqlcom = value; }
        }

        private SqlDataAdapter sda;
        public SqlDataAdapter Sda
        {
            get { return this.sda; }
            set { this.sda = value; }
        }

        private DataSet ds;
        public DataSet Ds
        {
            get { return this.ds; }
            set { this.ds = value; }
        }

        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AirTicketManagementBD;Integrated Security=True;";


        public DataAccess()
        {
            this.Sqlcon = new SqlConnection(connectionString);
            this.Sqlcon.Open();
        }

        /* private void QueryText(string query)
         {
             this.Sqlcom = new SqlCommand(query, this.Sqlcon);
         }

         public DataSet ExecuteQuery(string sql)
         {
             try
             {
                 this.QueryText(sql);
                 this.Sda = new SqlDataAdapter(this.Sqlcom);
                 this.Ds = new DataSet();
                 this.Sda.Fill(this.Ds);
                 return this.Ds;
             }
             catch (Exception exc)
             {
                 return null;
             }
         }

         public int ExecuteUpdateQuery(string sql)
         {
             this.QueryText(sql);
             int u = this.Sqlcom.ExecuteNonQuery();
             return u;
         }
        */
        //Query Function








        //////////////////////////////////// Login Validation////////////////////////////////
        public bool ValidateUser(string username, string password, out string role)
        {
            role = string.Empty;
            string sql = "SELECT Role FROM Users WHERE Username = @username AND Password = @password";
            SqlCommand cmd = new SqlCommand(sql, this.Sqlcon);

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    role = reader["Role"].ToString();
                    return true;
                }
            }
            return false;
        }

        ///////////////////////////////////////User CRUD Query//////////////////////////////
        //Create User
        public int InsertUser(string username, string password, string fullname, string email, string nationality, string role = "User")
        {
            // SQL command to insert user
            string sql = @"INSERT INTO Users (UserName, [Password], FullName, Role, Email, Nationality)
                   VALUES (@username, @password, @fullname, @role, @Email, @Nationality)";

            using (SqlCommand cmd = new SqlCommand(sql, this.Sqlcon))
            {
                // Add parameters safely
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@fullname", fullname);
                cmd.Parameters.AddWithValue("@role", role); // default "User"
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Nationality", nationality);

                // Execute query
                return cmd.ExecuteNonQuery(); // returns number of rows affected
            }
        }


    }
}
