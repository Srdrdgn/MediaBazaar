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
        public UC_RequestStore()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
            //listBox2.Items.Add(manager.GetAllProduct);
            

        }

        private void UC_RequestStore_Load(object sender, EventArgs e)
        {
            List<Product> products = manager.GetAllProduct();
            foreach (Product p in products)
            {
                lbxProducts.Items.Add(p);
            }
        }
    }
}
