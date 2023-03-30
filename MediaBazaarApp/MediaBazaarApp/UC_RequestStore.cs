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

        public UC_RequestStore()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
            store = new ManagementStore(_iStore);
            //listBox2.Items.Add(manager.GetAllProduct);
            lbxProducts.Items.Add("Iphone 14");
            lbxProducts.Items.Add("Hardware Disc");
            lbxProducts.Items.Add("Laptop");
            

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
            string product = (string)lbxProducts.SelectedItem;
            int quantity = int.Parse(tbQuantity.Text);
            
            lbxCart.Items.Add(product + ", " + quantity);
            tbQuantity.Clear();
        }

        private void btnClearLb_Click(object sender, EventArgs e)
        {
            lbxCart.Items.Clear();
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            string productName = lbxProducts.SelectedItem.ToString();
            int stock = Convert.ToInt32(tbQuantity.Text);

            store.SendRequest(productName, stock);


            MessageBox.Show("Request succesfully sent to your warehouse!");
            lbxCart.Items.Clear();
        }
    }
}
