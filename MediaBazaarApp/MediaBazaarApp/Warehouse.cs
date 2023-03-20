using LogicLayer;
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
    public partial class Warehouse : Form
    {
        private Employee _employee { get; }

        public Warehouse(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            UC_Stock uc = new UC_Stock();
            addUserControl(uc);
        }


        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelDesktop.Controls.Clear();
            panelDesktop.Controls.Add(userControl);
            userControl.BringToFront();
        }
        private void btnStock_Click(object sender, EventArgs e)
        {
            UC_RequestWarehouse uc = new UC_RequestWarehouse();
            addUserControl(uc);
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            UC_Delivery uc = new UC_Delivery();
            addUserControl(uc);
        }

        private void btnWHbackToForm_Click(object sender, EventArgs e)
        {
            AdminForm adminformForm = new AdminForm(_employee);
            adminformForm.Show();
            this.Hide();
        }

        private void panelDesktop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnOPT3_Click(object sender, EventArgs e)
        {
            UC_EditProduct uc = new UC_EditProduct();
            addUserControl(uc);
        }

        private void btnOPT2_Click(object sender, EventArgs e)
        {
            UC_AddProduct uc = new UC_AddProduct();
            addUserControl(uc);
        }

        private void btnOPT1_Click(object sender, EventArgs e)
        {
            UC_Stock uc = new UC_Stock();
            addUserControl(uc);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }


}
