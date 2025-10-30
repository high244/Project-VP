using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_VP
{
    public partial class Admin: Form
    {
        private string connectionString = @"Server=DESKTOP-J1G8544;Database=MinimartDB;Integrated Security=True;";
        public Admin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            AddProductForm addProductForm = new AddProductForm();
            addProductForm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DeleteProductForm deleteProductForm = new DeleteProductForm();
            deleteProductForm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SetStockForm setStockForm = new SetStockForm();
            setStockForm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            EditProductForm editProductForm = new EditProductForm();
            editProductForm.Show();
        }


        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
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
