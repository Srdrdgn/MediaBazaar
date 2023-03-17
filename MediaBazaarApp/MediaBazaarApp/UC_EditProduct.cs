using DataLayer;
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
    public partial class UC_EditProduct : UserControl
    {
        IWarehouse _iWarehouse = new DALWarehouse();
        ManagementWarehouse manager;

        public UC_EditProduct()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
            lbProducts.DataSource = manager.GetAllProduct();
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            string productName = txtEditProductName.Text;
            int stocks = Convert.ToInt32(txtEditStocks.Text);
            Decimal price = Convert.ToDecimal(txtEditPrice.Text);
            string category = txtEditCategory.Text;

            manager.editProduct(productName, stocks, price, category);
            MessageBox.Show("The information of this product has updated.");
        }

        private void lbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            //lbProducts.Items.Add(manager.GetAllProduct());
        }

        private void UC_EditProduct_Load(object sender, EventArgs e)
        {

        }
    }
}
