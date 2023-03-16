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
    public partial class UC_SeeAssignedEmployees : UserControl
    {
        IShiftAssigning shiftAssigning = new DALShiftAssigning();
        ManagementShift managementShift;

        public UC_SeeAssignedEmployees()
        {
            InitializeComponent();
            managementShift = new(shiftAssigning);
            RefreshListBox();
        }

        public void RefreshListBox()
        {
            lBAssignedEmployees.DataSource = managementShift.AssignedEmployees();
            lBAssignedEmployees.DisplayMember = ToString();
        }
        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lBAssignedEmployees.SelectedIndex < 0) return;
            int id = lBAssignedEmployees.SelectedIndex + 1;
            EditAssignedEmployee editAssignedEmployee = new(managementShift, id);
            editAssignedEmployee.Show();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int id = lBAssignedEmployees.SelectedIndex + 1;
            foreach (var item in managementShift.AssignedEmployees())
            { 
                   
            };
            Schedule schedule = new(id, null, null, false, false, false);

            managementShift.DeleteShift(schedule);
            RefreshListBox();
        }
    }
}
