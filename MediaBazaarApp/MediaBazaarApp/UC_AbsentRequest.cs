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
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazaarApp
{
    public partial class UC_AbsentRequest : UserControl
    {
        IEmployeeDAL employeeDAL = new DALEmployeeAdministration();
        IAbsent absentDAL = new AbsentDAL();
        public EmployeeManager employeeManager;
        public ManagementAbsent managementAbsent;
       
        public Absent absent = new Absent();
        public UC_AbsentRequest()
        {
            InitializeComponent();
            employeeManager = new EmployeeManager(employeeDAL);
            managementAbsent = new ManagementAbsent(absentDAL);
        }

        private void UC_AbsentRequest_Load(object sender, EventArgs e)
        {
            dgvAbsenceRequests.DataSource = managementAbsent.GetAbsentRequest();//lbAbsentRequests
            List<Absent> absent = managementAbsent.GetAbsentRequest();
            //foreach (Absent a in absent)
            //{
            //    lbAbsentRequests.Items.Add(a);
            //}

        }
        private void RefreshDataGrid()
        {
            dgvAbsenceRequests.DataSource = managementAbsent.GetAbsentRequest();
            //dgvEmployees.Columns["EmployeePassword"].Visible = false;
            dgvAbsenceRequests.Update();
            dgvAbsenceRequests.Refresh();
        }
        public static List<DateTime> EachDay(DateTime start, DateTime end, int interval = 1)
        {
            List<DateTime> dates = new List<DateTime>();
            for (DateTime date = start; date <= end; date = date.AddDays(interval))
            {
                dates.Add(date);
            }
            return dates;
        }
        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (absent == null)
            {
                MessageBox.Show("Please select an order from the list");
            }
            else
            {
                //TODO: add status to absent and make it changeable (pending, accepted, rejected), 

                managementAbsent.AcceptAbsenceRequest((int)dgvAbsenceRequests.CurrentRow.Cells["Id"].Value, (DateTime)dgvAbsenceRequests.CurrentRow.Cells["startDate"].Value, (DateTime)dgvAbsenceRequests.CurrentRow.Cells["endDate"].Value, (string)dgvAbsenceRequests.CurrentRow.Cells["reason"].Value);
                MessageBox.Show("The absence was approved"); //TODO: NULL on the DAL employeeID
                RefreshDataGrid();

                //Absent absent = (Absent)lbAbsentRequests.SelectedItem;
                //List<Absent> AssignedEmployees = managementAbsent.GetAbsentRequest().Where(x => x.Employee.Id == absent.Employee.employeeId).ToList();
                //foreach (DateTime day in EachDay(absent.StartDate, absent.EndDate))
                //{

                //    absent = new Absent(null, absent.Employee, day, day, null);


                //    if (AssignedEmployees.Any(o => o.Date == day.ToString("MM/dd/yyyy")))
                //    {
                //        MessageBox.Show($"This employee is already assigned on this date: {day.ToString("dd/MM/yyyy")}!");
                //    }
                //    else
                //    {
                //        managementShift.AddToShift(schedule);
                //        //MessageBox.Show($"Successfully added to shift {employee.Name} on date {day.ToString("dd/MM/yyyy")}");
                //    }
                //}
                //TODO: Remove employee from absent days, managementShift.DeleteShift on the sheduled dates

            }
            
            
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (absent == null)
            {
                MessageBox.Show("Please select an order from the list");
            }
            else
            {
                managementAbsent.RejectAbsenceRequest((int)dgvAbsenceRequests.CurrentRow.Cells["id"].Value);
                MessageBox.Show("The absence was rejected");//TODO: send mail to the employee regarding the absence
                RefreshDataGrid();
            }
            
        }
    }
}
