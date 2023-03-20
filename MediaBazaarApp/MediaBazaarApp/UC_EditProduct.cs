using DataLayer;
using LogicLayer;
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
    public partial class UC_EditProduct : UserControl
    {
        IWarehouse _iWarehouse = new DALWarehouse();
        ManagementWarehouse manager;
        

        public UC_EditProduct()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
            dgwEditProduct.DataSource = manager.GetAllProduct();
        }

        private void Refresh()
        {
            //lbProducts.Items.Clear();
            //List<Product> products = manager.GetAllProduct();
            //foreach (Product i in products)
            //{
            //    lbProducts.Items.Add(i);
            //}
        }
        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgwEditProduct.SelectedRows.Count == 1) 
            {
                DataGridViewRow row = dgwEditProduct.SelectedRows[0];

                int productID = Convert.ToInt32(row.Cells["productId"].Value); 
                string productName = txtEditProductName.Text;
                int stocks = Convert.ToInt32(txtEditStocks.Text);
                decimal price = Convert.ToDecimal(txtEditPrice.Text);
                string category = txtEditCategory.Text;

                manager.editProduct(productID, productName, stocks, price, category); 

               
                row.Cells["ProductName"].Value = productName;
                row.Cells["Stocks"].Value = stocks;
                row.Cells["Price"].Value = price;
                row.Cells["Category"].Value = category;
                MessageBox.Show("The information of this product has been updated.");

            }
            else 
            {
                MessageBox.Show("Failed to update product.");
            }

            //int selectedIndex = lbProducts.SelectedIndex;

            //if(selectedIndex >= 0)
            //{
            //    Product selectedProduct = (Product)lbProducts.SelectedItem;


            //    string productName = txtEditProductName.Text;
            //    int stocks = Convert.ToInt32(txtEditStocks.Text);
            //    Decimal price = Convert.ToDecimal(txtEditPrice.Text);
            //    string category = txtEditCategory.Text;

            //    selectedProduct.ProductName = productName;
            //    selectedProduct.Stocks = stocks;
            //    selectedProduct.Price = price;
            //    selectedProduct.Category = category;

            //    manager.editProduct(selectedProduct);


            //    manager.editProduct(productName, stocks, price, category);
            //    MessageBox.Show("The information of this product has updated.");
            //    Refresh();
            //}

            //else
            //{
            //    MessageBox.Show("You did not select any product yet!");
            //}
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
