using DataLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using LogicLayer.Management;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazaarApp
{
    public partial class UC_AddProduct : UserControl
    {
        IWarehouse _iWarehouse = new DALWarehouse();
        ManagementWarehouse manager;

        public UC_AddProduct()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
        }
         
        private void btnSubmitProduct_Click(object sender, EventArgs e)
        {
            try
            {
                string productName = txtProductName.Text;
                int stocks = Convert.ToInt32(txtStocks.Text);
                Decimal price = Convert.ToDecimal(txtPrice.Text);
                string category = txtCategory.Text;

                manager.createProduct(productName, stocks, price, category);

                MessageBox.Show("The product has added to the system !");
            }
            catch
            {
                MessageBox.Show("Please careful about the format !");
            }
           
        }

        private void UC_AddProduct_Load(object sender, EventArgs e)
        {

        }
    }
}
