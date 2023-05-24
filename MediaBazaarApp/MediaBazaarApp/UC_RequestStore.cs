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
    public partial class UC_RequestStore : UserControl
    {

        IWarehouse _iWarehouse = new DALWarehouse();
        ManagementWarehouse manager;
        IStore _iStore = new StoreDAL();
        ManagementStore store;
        Dictionary<string, int> cartItems = new Dictionary<string, int>();


        public UC_RequestStore()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
            store = new ManagementStore(_iStore);
            lbxProducts.DataSource = manager.GetAllProduct();

        }

        private void UpdateCartListBox()
        {
            lbxCart.Items.Clear();
            foreach (KeyValuePair<string, int> item in cartItems)
            {
                lbxCart.Items.Add(item.Key + ", " + item.Value);
            }
        }

        //private void UC_RequestStore_Load(object sender, EventArgs e)
        //{
        /* List<Product> products = manager.GetAllProduct();
         foreach (Product p in products)
         {
             lbxProducts.Items.Add(p);
         }
     }*/

        private void btnAddtoLB_Click(object sender, EventArgs e)
        {
            //string product = (string)lbxProducts.SelectedItem;
            //int quantity = int.Parse(tbQuantity.Text);

            //lbxCart.Items.Add(product + ", " + quantity);
            //tbQuantity.Clear();

            /*string product = (string)lbxProducts.SelectedItem;
            int quantity = int.Parse(tbQuantity.Text);
            

            if (cartItems.ContainsKey(product))
            {
                cartItems[product] += quantity;
            }
            else
            {
                cartItems.Add(product, quantity);
            }

            UpdateCartListBox();
            tbQuantity.Clear();*/
            /*Product product = (Product)lbxProducts.SelectedItem; // Cast the selected item to Product
            int quantity = int.Parse(tbQuantity.Text);

            if (product != null)
            {
                string productName = product.ProductName; // Get the product name
                if (cartItems.ContainsKey(productName))
                {
                    cartItems[productName] += quantity;
                }
                else
                {
                    cartItems.Add(productName, quantity);
                }

                UpdateCartListBox();
                tbQuantity.Clear();
            }*/
            Product product = (Product)lbxProducts.SelectedItem;
            int quantity;

            if (int.TryParse(tbQuantity.Text, out quantity))
            {
                if (quantity > 0)
                {
                    if (product != null)
                    {
                        string productName = product.ProductName;
                        if (cartItems.ContainsKey(productName))
                        {
                            cartItems[productName] += quantity;
                        }
                        else
                        {
                            cartItems.Add(productName, quantity);
                        }

                        UpdateCartListBox();
                        tbQuantity.Clear();
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid quantity greater than 0.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric quantity.");
            }
        }

        private void btnClearLb_Click(object sender, EventArgs e)
        {
            lbxCart.Items.Clear();
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            //string productName = lbxProducts.SelectedItem.ToString();
            //int stock = Convert.ToInt32(tbQuantity.Text);

            //store.SendRequest(productName, stock);



            //MessageBox.Show("Request succesfully sent to the warehouse!");
            //lbxCart.Items.Clear();
            foreach (KeyValuePair<string, int> item in cartItems)
            {
                store.SendRequest(item.Key, item.Value);
            }

            MessageBox.Show("Request succesfully sent to the warehouse!");
            cartItems.Clear();
            UpdateCartListBox();

        }

        private void UC_RequestStore_Load(object sender, EventArgs e)
        {

        }

        private void lbxProducts_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
