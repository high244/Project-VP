using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Project_VP
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server=DESKTOP-J1G8544;Database=MinimartDB;Integrated Security=True;";

        // Get and set methods for User
        public string Username { get; set; }
        public string Password { get; set; }
        public Form1()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            // Set username and password from textboxes
            Username = textBox1.Text;
            Password = textBox2.Text;

            // Attempt login
            string role = AuthenticateUser(Username, Password);
            if (role != null)
            {
                MessageBox.Show($"Login successful! Welcome, {role}");

                // Redirect based on role
                if (role == "Admin")
                {
                    // Open Admin form or perform admin-specific actions
                  Admin adminpage = new Admin();
                    adminpage.Show();
                    this.Hide();
                }
                else if (role == "User")
                {
                    // Open User form or perform user-specific actions
                    Halaman_Utaman mainpage = new Halaman_Utaman();
                    mainpage.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password!");
            }
        }

        private string AuthenticateUser(string username, string password)
        {
            string role = null;

            // SQL query to get the role of the user
            string query = "SELECT Role FROM Users WHERE Username = @Username AND Password = @Password";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Add parameters to the query to prevent SQL injection
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        // Execute the query and retrieve the role
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            role = result.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }

            return role;

        }

        }
}

