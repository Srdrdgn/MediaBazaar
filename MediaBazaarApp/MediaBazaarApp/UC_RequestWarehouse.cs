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
    public partial class UC_RequestWarehouse : UserControl
    {

        IWarehouse _iWarehouse = new DALWarehouse();
        ManagementWarehouse manager;
        IStore _iStore = new StoreDAL();
        ManagementStore store;
        public UC_RequestWarehouse()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
            store = new ManagementStore(_iStore);
        }

        private void UC_RequestWarehouse_Load(object sender, EventArgs e)
        {
            List<Store> list = store.GetAllRequests();
            foreach (Store i in list)
            {
                lbRequestsWarehouse.Items.Add(i);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (lbRequestsWarehouse.SelectedIndex != -1)
            //{
            //    // Remove the selected item from the listbox
            //    lbRequestsWarehouse.Items.RemoveAt(lbRequestsWarehouse.SelectedIndex);
            //}
            if (lbRequestsWarehouse.SelectedIndex != -1)
            {
                Store selectedRequest = (Store)lbRequestsWarehouse.SelectedItem;
                int productId = selectedRequest.ProductID;

                store.RemoveRequest(productId);
                lbRequestsWarehouse.Items.Remove(selectedRequest);
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //lbRequestsWarehouse.Items.Add("Iphone 14, 10");
            //lbRequestsWarehouse.Items.Add("Hardware Disc, 25");
            //lbRequestsWarehouse.Items.Add("Laptop, 5");
        }

        private void btnSent_Click(object sender, EventArgs e)
        {

            if (lbRequestsWarehouse.SelectedIndex != -1)
            {
                lbRequestsWarehouse.Items[lbRequestsWarehouse.SelectedIndex] += ", has been successfully sent!";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lbRequestsWarehouse.Items.Clear();
        }

        private void lbRequestsWarehouse_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
