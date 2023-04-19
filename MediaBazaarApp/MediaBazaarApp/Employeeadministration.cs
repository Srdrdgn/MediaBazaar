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
    public partial class Employee_Administration : Form
    {
        private Employee _employee { get; }

        public Employee_Administration(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            UC_AddEmployee uc = new UC_AddEmployee();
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

        

        private void btnESbackToForm_Click(object sender, EventArgs e)
        {
            AdminForm adminformForm = new AdminForm(_employee);
            adminformForm.Show();
            this.Hide();
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {

        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            UC_AddEmployee uc = new UC_AddEmployee();
            addUserControl(uc);
        }

        private void btnOPT2_Click(object sender, EventArgs e)
        {

        }

        private void btnViewEmployee_Click(object sender, EventArgs e)
        {
            UC_ViewEmployee uc = new UC_ViewEmployee();
            addUserControl(uc);
        }

        private void btnEditEmployee_Click(object sender, EventArgs e)
        {
            UC_EditEmployee uc = new UC_EditEmployee();
            addUserControl((uc));
        }

        private void btnESbackToForm_Click_1(object sender, EventArgs e)
        {
            AdminForm adminformForm = new AdminForm(_employee);
            adminformForm.Show();
            this.Hide();
        }

        private void btnAbsentRequests_Click(object sender, EventArgs e)
        {
            UC_AbsentRequest uc = new UC_AbsentRequest();
            addUserControl(uc);
        }
    }




}
