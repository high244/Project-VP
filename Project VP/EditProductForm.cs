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
    public partial class EditProductForm: Form
    {
        private string connectionString = @"Server=DESKTOP-J1G8544;Database=MinimartDB;Integrated Security=True;";
        public EditProductForm()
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
                            listBox1.Items.Add(productDetails); // Add products to the ListBox
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading products: " + ex.Message);
                }
            }
        }

        private void LoadProductDetails(string productCode)
        {
            string query = "SELECT KodeBarang, NamaBarang, Harga FROM Barang WHERE KodeBarang = @KodeBarang";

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
                        // Set the TextBox fields with the product details
                        textBox1.Text = reader["KodeBarang"].ToString();  // Set product code in textBox1
                        textBox2.Text = reader["NamaBarang"].ToString();  // Set product name in textBox2
                        textBox3.Text = reader["Harga"].ToString();       // Set product price in textBox3
                    }
                    else
                    {
                        // If no product is found with the provided productCode, clear the textboxes
                        textBox1.Clear();
                        textBox2.Clear();
                        textBox3.Clear();
                        MessageBox.Show("Product not found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading product details: " + ex.Message);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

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

                // Fetch the product name and price from the database and display them in the respective fields
                LoadProductDetails(selectedProductCode);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kodeBarang = textBox1.Text;
            string namaBarang = textBox2.Text;
            decimal harga;
            if (decimal.TryParse(textBox3.Text, out harga)) // Check if price input is valid
            {
                // SQL query to update the product's name and price in the database
                string query = "UPDATE Barang SET NamaBarang = @NamaBarang, Harga = @Harga WHERE KodeBarang = @KodeBarang";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@NamaBarang", namaBarang);
                        cmd.Parameters.AddWithValue("@Harga", harga);
                        cmd.Parameters.AddWithValue("@KodeBarang", kodeBarang);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Product updated successfully!");
                        this.Close(); // Close the form after updating the product details
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating product: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid price.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the form without saving changes
        }
    }
}
