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
    public partial class ShiftScheduling : Form
    {
        private Employee _employee { get; }

        public ShiftScheduling(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            UC_AssignEmployee uc = new UC_AssignEmployee();
            addUserControl(uc);
        }


        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelDesktopSS.Controls.Clear();
            panelDesktopSS.Controls.Add(userControl);
            userControl.BringToFront();
        }


        private void btnAssign_Click(object sender, EventArgs e)
        {
            UC_AssignEmployee uc = new UC_AssignEmployee();
            addUserControl(uc);
        }

        private void btnSSbackToForm_Click(object sender, EventArgs e)
        {
            AdminForm adminformForm = new AdminForm(_employee);
            adminformForm.Show();
            this.Hide();
        }

        private void btnAssignedEmployees_Click(object sender, EventArgs e)
        {
            UC_SeeAssignedEmployees uc = new UC_SeeAssignedEmployees();
            addUserControl(uc);
        }

        private void btnSickPeople_Click(object sender, EventArgs e)
        {
            UC_SickPeople uc = new();
            addUserControl(uc);
        }

        private void btnStatisticsSick_Click(object sender, EventArgs e)
        {
            UC_StatisticsForSick uc = new();
            addUserControl(uc);
        }

        private void btnAssignAutomatic_Click(object sender, EventArgs e)
        {
            UC_AutomaticSchedule uc = new UC_AutomaticSchedule();
            addUserControl(uc);
        }
    }
}
