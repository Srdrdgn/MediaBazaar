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
        private Product selectedProduct = new Product();
        

        public UC_EditProduct()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
            //lbEditProduct.DataSource = manager.GetAllProduct();
        }

        private void Refresh()
        {
            lbEditProduct.Items.Clear();
            List<Product> products = manager.GetAllProduct();
            foreach (Product i in products)
            {
                lbEditProduct.Items.Add(i);
            }
        }

        private void Clear()
        {
            txtEditProductName.Text = "";
            txtEditStocks.Text = "";
            txtEditPrice.Text = "";
            txtEditCategory.Text = "";
        }

        private Product SelectedProduct()
        {
            Product product;
            object selectedProduct = lbEditProduct.SelectedItem;
            product = (Product)selectedProduct;
            return product;
        }
        private void btnEditProduct_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtEditProductName.Text != String.Empty &&
                    txtEditStocks.Text != String.Empty &&
                    txtEditPrice.Text != String.Empty &&
                    txtEditCategory.Text != String.Empty)
                    
                {
                    selectedProduct.ProductName = txtEditProductName.Text;
                    selectedProduct.Stock = Convert.ToInt32(txtEditStocks.Text);
                    selectedProduct.Price = Convert.ToInt32(txtEditPrice.Text);
                    selectedProduct.Category = txtEditCategory.Text;

                    manager.editProduct(selectedProduct);
                    Clear();
                    Refresh();
                }
                else
                {
                    MessageBox.Show("Please fill in all fields !");
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }


            //if (dgwEditProduct.SelectedRows.Count == 1) 
            //{
            //    DataGridViewRow row = dgwEditProduct.SelectedRows[0];

            //    int productID = Convert.ToInt32(row.Cells["productId"].Value); 
            //    string productName = txtEditProductName.Text;
            //    int stock = Convert.ToInt32(txtEditStocks.Text);
            //    decimal price = Convert.ToDecimal(txtEditPrice.Text);
            //    string category = txtEditCategory.Text;

            //    manager.editProduct(productID, productName, stock, price, category); 


            //    row.Cells["ProductName"].Value = productName;
            //    row.Cells["Stocks"].Value = stocks;
            //    row.Cells["Price"].Value = price;
            //    row.Cells["Category"].Value = category;
            //    MessageBox.Show("The information of this product has been updated.");

            //}
            //else 
            //{
            //    MessageBox.Show("Failed to update product.");
            //}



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
            List<Product> products = manager.GetAllProduct();
            foreach (Product i in products)
            {
                lbEditProduct.Items.Add(i);
            }
        }

        private void lbEditProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedProduct = SelectedProduct();
            txtEditProductName.Text = selectedProduct.ProductName;
            txtEditStocks.Text = selectedProduct.Stock.ToString();
            txtEditPrice.Text = selectedProduct.Price.ToString();
            txtEditCategory.Text = selectedProduct.Category;
            
        }

        private void btnEditProductFilter_Click(object sender, EventArgs e)
        {
            lbEditProduct.Items.Clear();

            List<Product> products = manager.GetAllProduct();
            string filter;

            foreach (Product p in products)
            {
                filter = "";
                filter = $"{p}";

                if (filter.Contains(txtEditProductSearch.Text, StringComparison.OrdinalIgnoreCase))
                {
                    lbEditProduct.Items.Add(p);
                }
            }
        }
    }
}
