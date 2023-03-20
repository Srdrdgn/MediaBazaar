using Class_Library.Data_Access_Layer;
using DataLayer;
using LogicLayer.Container;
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
            dgwDelivery.DataSource = manager.displayDeliveryProduct();

            //try
            //{
            //    using (SqlConnection conn = DataBaseConnection.CreateConnection())
            //    {
            //        string sql = "SELECT productName, stocks FROM Product ORDER BY productID";
            //        SqlCommand cmd = new SqlCommand(sql, conn);

            //        conn.Open();
            //        SqlDataReader dr = cmd.ExecuteReader();
            //        List<ProductDisplay> products = new List<ProductDisplay>();

            //        while (dr.Read())
            //        {
            //            ProductDisplay product = new ProductDisplay(productName: dr.GetString("productName"), stocks: dr.GetInt32("stocks"));
            //            products.Add(product);
            //        }
            //        dgwDelivery.DataSource = products;
            //    }
                

            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgwDelivery.SelectedRows.Count == 1) 
            {
                DataGridViewRow row = dgwDelivery.SelectedRows[0];

                
                int stocks = Convert.ToInt32(txtStockAmountDelivery.Text);
                string productName = row.Cells["productName"].Value.ToString();

                manager.delivery(productName, stocks);

                
                row.Cells["Stocks"].Value = stocks;
                
                MessageBox.Show("The product has been sent to the store.");

            }
            else
            {
                MessageBox.Show("Failed to update product.");
            }
        }
    }
}
