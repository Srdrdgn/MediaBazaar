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
    public partial class UC_Stock : UserControl
    {

        IWarehouse _iWarehouse = new DALWarehouse();
        ManagementWarehouse manager;

        public UC_Stock()
        {
            InitializeComponent();
            manager = new ManagementWarehouse(_iWarehouse);
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void UC_Stock_Load(object sender, EventArgs e)
        {
            dtwStocks.DataSource = manager.GetAllProduct();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            manager.removeProduct((int)dtwStocks.CurrentRow.Cells["productID"].Value);
            MessageBox.Show("The selected product has removed.");
        }
    }
}
