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
    public partial class SetStockForm: Form
    {
        private string connectionString = @"Server=DESKTOP-J1G8544;Database=MinimartDB;Integrated Security=True;";

        public SetStockForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            string query = "SELECT KodeBarang, NamaBarang FROM Barang";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            string productDetails = $"{reader["KodeBarang"]} - {reader["NamaBarang"]}";
                            listBox1.Items.Add(productDetails); // Add product to the ListBox
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading products: " + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string kodeBarang = textBox1.Text;
            string namaBarang = textBox2.Text;
            int stok;
            if (int.TryParse(textBox3.Text, out stok)) // Check if stock input is valid
            {
                // SQL query to update the product's stock in the database
                string query = "UPDATE Barang SET Stok = @Stok WHERE KodeBarang = @KodeBarang";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@Stok", stok);
                        cmd.Parameters.AddWithValue("@KodeBarang", kodeBarang);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Stock updated successfully!");
                        this.Close(); // Close the form after updating the stock
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating stock: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid stock value.");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                // Get the selected item from the ListBox (formatted as "KodeBarang - NamaBarang")
                string selectedItem = listBox1.SelectedItem.ToString();

                // Extract the KodeBarang (product code) from the selected item
                string selectedProductCode = selectedItem.Split('-')[0].Trim();

                // Set the KodeBarang text box to the selected product code
                textBox1.Text = selectedProductCode;

                // Fetch the product name and stock from the database and display them in the respective fields
                LoadProductDetails(selectedProductCode);
            }
        }

        private void LoadProductDetails(string productCode)
        {
            string query = "SELECT NamaBarang, Stok FROM Barang WHERE KodeBarang = @KodeBarang";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@KodeBarang", productCode);

                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        // Set the NamaBarang (product name) and Stok (stock) fields
                        textBox2.Text = reader["NamaBarang"].ToString();
                        textBox3.Text = reader["Stok"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading product details: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the form without saving changes
        }
    }
}
