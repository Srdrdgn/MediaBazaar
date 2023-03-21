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
    public partial class UC_RequestWarehouse : UserControl
    {

        IWarehouse _iWarehouse = new DALWarehouse();
        ManagementWarehouse manager;
        public UC_RequestWarehouse()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
        }

        private void UC_RequestWarehouse_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lbRequestsWarehouse.SelectedIndex != -1)
            {
                // Remove the selected item from the listbox
                lbRequestsWarehouse.Items.RemoveAt(lbRequestsWarehouse.SelectedIndex);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            lbRequestsWarehouse.Items.Add("Iphone 14, 10");
            lbRequestsWarehouse.Items.Add("Hardware Disc, 25");
            lbRequestsWarehouse.Items.Add("Laptop, 5");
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
    }
}
