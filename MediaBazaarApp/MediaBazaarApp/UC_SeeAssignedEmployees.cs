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
    public partial class UC_SeeAssignedEmployees : UserControl
    {
        IShiftAssigning shiftAssigning = new DALShiftAssigning();
        ManagementShift managementShift;

        public UC_SeeAssignedEmployees()
        {
            InitializeComponent();
            managementShift = new(shiftAssigning);
            lBAssignedEmployees.DataSource = managementShift.ListAssignedEmployees();
            lBAssignedEmployees.DisplayMember = ToString();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lBAssignedEmployees.SelectedIndex < 0) return;
            int id = lBAssignedEmployees.SelectedIndex + 1;
            EditAssignedEmployee editAssignedEmployee = new(managementShift, id);
            editAssignedEmployee.Show();
        }
    }
}
