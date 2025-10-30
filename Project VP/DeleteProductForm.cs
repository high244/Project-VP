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
    public partial class DeleteProductForm : Form
    {
        public DeleteProductForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private string connectionString = @"Server=DESKTOP-J1G8544;Database=MinimartDB;Integrated Security=True;";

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
                            checkedListBox1.Items.Add(productDetails);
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
            foreach (var selectedItem in checkedListBox1.CheckedItems)
            {
                string selectedProduct = selectedItem.ToString();
                string productCode = selectedProduct.Split('-')[0].Trim(); // Extract the product code

                DeleteProductFromDatabase(productCode);
            }

            MessageBox.Show("Selected products have been deleted.");
            this.Close(); // Close the form after deletion
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    
    private void DeleteProductFromDatabase(string productCode)
        {
            string query = "DELETE FROM Barang WHERE KodeBarang = @KodeBarang";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@KodeBarang", productCode);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting product: " + ex.Message);
                }
            }
        }
    }
}
