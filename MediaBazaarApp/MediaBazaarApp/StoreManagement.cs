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
    public partial class StoreManagement : Form
    {
        private Employee _employee { get; }

        public StoreManagement(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            UC_RequestStore uc = new UC_RequestStore();
            addUserControl(uc);
        }

        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelDesktopSM.Controls.Clear();
            panelDesktopSM.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void StoreManagement_Load(object sender, EventArgs e)
        {

        }

        private void panelDesktop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            UC_RequestStore uc = new UC_RequestStore();
            addUserControl(uc);
        }

        private void btnLunch_Click(object sender, EventArgs e)
        {
            UC_something uc = new UC_something();
            addUserControl(uc);
        }

        private void btnSMbackToForm_Click(object sender, EventArgs e)
        {
            AdminForm adminformForm = new AdminForm(_employee);
            adminformForm.Show();
            this.Hide();
        }

        private void panelDesktopSM_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
