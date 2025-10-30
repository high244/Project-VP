using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_VP
{
    public partial class AddProductForm : Form
    {
        private string connectionString = @"Server=DESKTOP-J1G8544;Database=MinimartDB;Integrated Security=True;";
        public AddProductForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kodeBarang = textBox1.Text;
            string namaBarang = textBox2.Text;
            decimal harga = Convert.ToDecimal(textBox3.Text);
            int stok = Convert.ToInt32(textBox4.Text);

            // SQL query to insert the product into the database
            string query = "INSERT INTO Barang (KodeBarang, NamaBarang, Harga, Stok) VALUES (@KodeBarang, @NamaBarang, @Harga, @Stok)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@KodeBarang", kodeBarang);
                    cmd.Parameters.AddWithValue("@NamaBarang", namaBarang);
                    cmd.Parameters.AddWithValue("@Harga", harga);
                    cmd.Parameters.AddWithValue("@Stok", stok);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product added successfully!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding product: " + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
