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
    public partial class UC_AssignEmployee : UserControl
    {
        IEmployee _iEmployee  = new DALEmployees();
        IShiftAssigning _iShiftAssigning = new DALShiftAssigning();

        public UC_AssignEmployee()
        {
            InitializeComponent();
            ManagementEmployees managementEmployees = new ManagementEmployees(_iEmployee);
            lBListOfEmployees.DataSource = managementEmployees.ListEmployees();
            lBListOfEmployees.DisplayMember = ToString();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Employee employee = (Employee)lBListOfEmployees.SelectedItem;
            string dateselected = dTAssignSchedule.Value.ToString("yyyy-MM-dd");
            bool morning = cKMorning.Checked;
            bool afternoon = cKAfternoon.Checked;
            bool evening = cKEvening.Checked;

            Schedule schedule = new Schedule(null, employee, dateselected, morning, afternoon, evening);

            ManagementShift managementShift = new(_iShiftAssigning);
            managementShift.AddToShift(schedule);
            MessageBox.Show($"Successfully added to shift {employee.Name}");
        }
    }
}
