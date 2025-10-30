using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Project_VP
{
    public partial class Halaman_Utaman : Form
    {
        // Connection string to your database
        private string connectionString = @"Server=DESKTOP-J1G8544;Database=MinimartDB;Integrated Security=True;";

        // A list to store available products fetched from the database
        private List<Product> availableProducts = new List<Product>();

        // A list to keep the selected items in the shopping list
        private List<Product> shoppingList = new List<Product>();

        public Halaman_Utaman()
        {
            InitializeComponent();
            LoadAvailableProducts();
        }

        // Product class to hold product details
        public class Product
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Stok { get; set; }
        }

        // Method to load products from the database and display them in the list box
        private void LoadAvailableProducts()
        {
            string query = "SELECT KodeBarang, NamaBarang, Harga, Stok FROM Barang";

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
                            Product product = new Product
                            {
                                Code = reader["KodeBarang"].ToString(),
                                Name = reader["NamaBarang"].ToString(),
                                Price = Convert.ToDecimal(reader["Harga"]),
                                Stok = Convert.ToInt32(reader["Stok"])
                            };
                            availableProducts.Add(product);

                            listBox2.Items.Add($"{product.Code} - {product.Name} - Stok: {product.Stok}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading products: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem != null)
            {
                // Get the selected item from listBox2 (formatted as "KodeBarang - NamaBarang")
                string selectedItem = listBox2.SelectedItem.ToString();

                // Extract the KodeBarang (product code) from the selected item
                string selectedProductCode = selectedItem.Split('-')[0].Trim();

                // Find the corresponding product in availableProducts
                Product selectedProduct = availableProducts.Find(p => p.Code == selectedProductCode);

                if (selectedProduct != null)
                {
                    // Check if there is enough stock
                    if (selectedProduct.Stok > 0)
                    {
                        // Add the product to the shopping cart (listBox1)
                        shoppingList.Add(selectedProduct);
                        listBox1.Items.Add($"{selectedProduct.Code} - {selectedProduct.Name} ");

                        // Update the stock in the availableProducts list (decrease the stock)
                        selectedProduct.Stok -= 1;

                        // Update the stock in the database
                        UpdateProductStockInDatabase(selectedProduct);

                        // Update the total price
                        UpdateTotal();
                    }
                    else
                    {
                        MessageBox.Show("Sorry, this product is out of stock.");
                    }
                }
                else
                {
                    MessageBox.Show("Product not found in available products.");
                }
            }
            else
            {
                MessageBox.Show("Please select a product from the search results.");
            }
        }

        private void UpdateTotal()
        {
            decimal totalPrice = 0;
            foreach (var product in shoppingList)
            {
                totalPrice += product.Price;
            }

            textBox2.Text = totalPrice.ToString("0");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            shoppingList.Clear();
            listBox1.Items.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        private bool isReceiptGenerated = false;

        private void button2_Click(object sender, EventArgs e)
        {
            if (isReceiptGenerated)
            {
                // If the receipt has already been generated, exit the method
                MessageBox.Show("Receipt has already been generated. Please reset to start a new transaction.");
                return;
            }

            try
            {
                // Set the flag to true to prevent multiple receipt generations
                isReceiptGenerated = true;

                // Generate the receipt
                string receipt = GenerateReceipt();

                // Display the receipt content in a message box (or print it)
                MessageBox.Show(receipt);

                // Clear the shopping list and reset fields
                ClearForm();
            }
            finally
            {
                // Reset the flag after the receipt is generated, so it allows a new transaction
                isReceiptGenerated = false;
            }
        }

        private void ClearForm()
        {
            // Clear the shopping list and reset fields
            shoppingList.Clear();
            listBox1.Items.Clear(); // Clear the shopping cart listbox
            textBox2.Clear();  // Clear the total price
            textBox3.Clear(); // Clear the money received input
            textBox4.Clear(); // Clear the change field

            // Optionally clear the available product list as well
            listBox2.Items.Clear(); // Clear the available products listbox
        }

        private string GenerateReceipt()
        {
            StringBuilder receiptBuilder = new StringBuilder();

            // Add store name and title
            receiptBuilder.AppendLine("MINIMART");
            receiptBuilder.AppendLine("=================================");

            // Add the date and time of purchase
            receiptBuilder.AppendLine("Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            receiptBuilder.AppendLine("=================================");

            // Add purchased items
            decimal totalPrice = 0;
            receiptBuilder.AppendLine("Items Purchased:");
            foreach (var product in shoppingList)
            {
                // Format the price as Indonesian Rupiah (Rp)
                receiptBuilder.AppendLine($"{product.Name} - {product.Price.ToString("C0", new CultureInfo("id-ID"))} - Stock: {product.Stok}");
                totalPrice += product.Price;
            }

            // Add total price
            receiptBuilder.AppendLine("=================================");
            receiptBuilder.AppendLine($"Total Price: {totalPrice.ToString("C0", new CultureInfo("id-ID"))}");

            // Add payment details
            decimal moneyReceived = decimal.Parse(textBox3.Text);
            decimal change = decimal.Parse(textBox4.Text);
            receiptBuilder.AppendLine($"Amount Received: {moneyReceived.ToString("C0", new CultureInfo("id-ID"))}");
            receiptBuilder.AppendLine($"Change: {change.ToString("C0", new CultureInfo("id-ID"))}");

            // Add footer
            receiptBuilder.AppendLine("=================================");
            receiptBuilder.AppendLine("Thank you for shopping with us!");
            receiptBuilder.AppendLine("Visit Again!");

            return receiptBuilder.ToString();
        }

        // Update stock in the database after purchase
        private void UpdateProductStockInDatabase(Product product)
        {
            string query = "UPDATE Barang SET Stok = @Stok WHERE KodeBarang = @KodeBarang";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@Stok", product.Stok); // Updated stock value
                    cmd.Parameters.AddWithValue("@KodeBarang", product.Code); // Product code

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating stock: " + ex.Message);
                }
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox2.Text, out decimal totalPrice) && decimal.TryParse(textBox3.Text, out decimal moneyReceived))
            {
                // If the money received is greater than or equal to the total price
                if (moneyReceived >= totalPrice)
                {
                    decimal change = moneyReceived - totalPrice;
                    textBox4.Text = change.ToString("0"); // Format the change as currency (Rp)
                }
            }
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Show the Login form
            Form1 loginForm = new Form1();
            loginForm.Show();
        }
    }
}
