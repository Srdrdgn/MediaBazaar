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
    public partial class Employee_Administration : Form
    {
        public Employee_Administration()
        {
            InitializeComponent();
            UC_Schedule uc = new UC_Schedule();
            addUserControl(uc);
        }
        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelDesktopES.Controls.Clear();
            panelDesktopES.Controls.Add(userControl);
            userControl.BringToFront();
        }
        private void btnSchedule_Click(object sender, EventArgs e)
        {
            UC_Schedule uc = new UC_Schedule();
            addUserControl(uc);
        }

        private void Employee_Scheduling_Load(object sender, EventArgs e)
        {

        }

        private void btnESbackToForm_Click(object sender, EventArgs e)
        {
            AdminForm adminformForm = new AdminForm();
            adminformForm.Show();
            this.Hide();
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {

        }
    }




}
