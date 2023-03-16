using DataLayer;
using LogicLayer.Interface;
using LogicLayer.Management;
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

namespace MediaBazaarApp
{
    public partial class UC_Delivery : UserControl
    {
        IWarehouse _iWarehouse = new DALWarehouse();
        ManagementWarehouse manager;
        public UC_Delivery()
        {
            InitializeComponent();
            manager = new(_iWarehouse);
            
        }

        SqlConnection connection;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UC_Delivery_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Get the selected row in the DataGridView
            DataGridViewRow selectedRow = dgwDelivery.SelectedRows[0];

            // Get the current quantity value from the DataGridView
            int currentStocks = (int)selectedRow.Cells["Stocks"].Value;

            // Get the new quantity value from the TextBox
            int newStocks = int.Parse(txtStockAmountDelivery.Text);

            // Calculate the difference between the current and new quantities
            int stocksDifference = newStocks - currentStocks;

            // Update the quantity value in the DataGridView and in the database
            selectedRow.Cells["stocks"].Value = newStocks;

            // Update the quantity value in the database using a SQL UPDATE statement
            string updateStatement = "UPDATE Product1 SET stocks = stocks + @stocksDifference WHERE productID=@productID";
            using (SqlCommand command = new SqlCommand(updateStatement, connection))
            {
                command.Parameters.AddWithValue("@stocksDifference", stocksDifference);
                command.Parameters.AddWithValue("@productID", selectedRow.Cells["ProductID"].Value);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }
    }
}
