using LogicLayer.Container;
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
        public UC_AddProduct()
        {
            InitializeComponent();
        }

        ManagementWarehouse manager = new ManagementWarehouse();
         
        private void btnSubmitProduct_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text;
            int stocks = Convert.ToInt32(txtStocks.Text);
            Decimal price = Convert.ToDecimal(txtPrice.Text);
            string category = txtCategory.Text;

            manager.createProduct(productName, stocks, price, category);

            MessageBox.Show("The product has added to the system !");
        }
    }
}
