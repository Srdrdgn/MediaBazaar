using LogicLayer.Container;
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
    public partial class EditAssignedEmployee : Form
    {
        ManagementShift managementShift;
        int? id;

        public EditAssignedEmployee(ManagementShift _managementShift, int? _id)
        {
            InitializeComponent();
            managementShift = _managementShift;
            id = _id;

            btnEditEmployee.DialogResult = DialogResult.OK;

            foreach (var item in managementShift.AssignedEmployees())
            {
                if (id == item.Id)
                {
                    dTEditShift.Value = DateTime.ParseExact(item.Date, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                    cBMorning.Checked = item.Morning;
                    cBAfternoon.Checked = item.Afternoon;
                    cBEvening.Checked = item.Evening;
                }
            }
        }

        private void btnEditEmployee_Click(object sender, EventArgs e)
        {
            if (cBMorning.Checked != false || cBAfternoon.Checked != false || cBEvening.Checked != false)
            {
                foreach (var item in managementShift.AssignedEmployees())
                {
                    if (id == item.Id)
                    {
                        string dateselected = dTEditShift.Value.ToString("yyyy-MM-dd");
                        bool morning = cBMorning.Checked;
                        bool afternoon = cBAfternoon.Checked;
                        bool evening = cBEvening.Checked;
                        Schedule schedule = new(item.Id, item.Employee, dateselected, morning, afternoon, evening);
                        managementShift.EditShift(schedule);
                        this.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("You did not selected any shifts!");
            }
        }
    }
}
