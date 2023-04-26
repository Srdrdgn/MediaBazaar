using DataLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using LogicLayer.Management;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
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
        IEmployeeDAL employeeDAL = new DALEmployeeAdministration();


        public UC_SeeAssignedEmployees()
        {
            InitializeComponent();
            managementShift = new(shiftAssigning, employeeDAL);
            RefreshListBox();
            lBAssignedEmployees.ClearSelected();
        }

        public void RefreshListBox()
        {
            lBAssignedEmployees.DataSource = managementShift.AssignedEmployees();
            lBAssignedEmployees.DisplayMember = ToString();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lBAssignedEmployees.SelectedItem != null)
            {
                Schedule scheduleselected = lBAssignedEmployees.SelectedItem as Schedule;
                if (scheduleselected.Id <= 0) return;
                int? id = scheduleselected.Id;

                Schedule schedule = new(id, null, null, false, false, false);

                managementShift.DeleteShift(schedule);
                RefreshListBox();
            }
            else
            {
                MessageBox.Show("You did not selected any employees!");
            }
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (lBAssignedEmployees.SelectedItem != null)
            {
                Schedule scheduleselected = lBAssignedEmployees.SelectedItem as Schedule;
                if (scheduleselected.Id <= 0) return;
                int? id = scheduleselected.Id;
                using (EditAssignedEmployee editAssignedEmployee = new(managementShift, id))
                {
                    var result = editAssignedEmployee.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        RefreshListBox();
                    }
                }
            }
            else
            {
                MessageBox.Show("You did not selected any employees!");
            }
        }

        private void dtFilterCalendar_ValueChanged(object sender, EventArgs e)
        {
            string date = dtFilterCalendar.Value.ToString("MM/dd/yyyy", new CultureInfo("en-GB"));
            lBAssignedEmployees.DataSource = null;
            lBAssignedEmployees.DataSource = managementShift.AssignedEmployees().Where(x => x.Date == date).Select(x => x).ToArray();
        }


    }
}
