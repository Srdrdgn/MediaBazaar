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
        IEmailHandler mailHandler/* = new EmailHandler()*/;
        public EmployeeManager employeeManager;
        public ManagementAbsent managementAbsent;
        public EmailHandler emailHandler;
       
        public Absent absent = new Absent();
        public UC_AbsentRequest()
        {
            InitializeComponent();
            employeeManager = new EmployeeManager(employeeDAL);
            managementAbsent = new ManagementAbsent(absentDAL);
            emailHandler = new EmailHandler(mailHandler);
        }

        private void UC_AbsentRequest_Load(object sender, EventArgs e)
        {
            dgvAbsenceRequests.DataSource = managementAbsent.GetAbsentRequest();
            //lbAbsentRequests
            //List<Absent> absent = managementAbsent.GetAbsentRequest();
            ////foreach (Absent a in absent)
            ////{
            ////    lbAbsentRequests.Items.Add(a);
            ////}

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
                MessageBox.Show("Please select an Absence Request from the list");
            }
            else
            {

                managementAbsent.AcceptAbsenceRequest((int)dgvAbsenceRequests.CurrentRow.Cells["Id"].Value, (DateTime)dgvAbsenceRequests.CurrentRow.Cells["startDate"].Value, (DateTime)dgvAbsenceRequests.CurrentRow.Cells["endDate"].Value, (string)dgvAbsenceRequests.CurrentRow.Cells["reason"].Value);
                Employee employee = (Employee)dgvAbsenceRequests.CurrentRow.Cells["Employee"].Value;
                
                
                emailHandler.SendMail(employee.employeeEmail, "Your Absence was accepted",
                $"Dear employee,\n\n" +
                $"Your Absence was accepted during the period of  {(DateTime)dgvAbsenceRequests.CurrentRow.Cells["startDate"].Value} to {(DateTime)dgvAbsenceRequests.CurrentRow.Cells["endDate"].Value}\n\n" +
                $"Thank you,\n Media Bazaar");
                MessageBox.Show("The absence was approved, an email was sent to the Employee");
                RefreshDataGrid();
            }


        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (absent == null)
            {
                MessageBox.Show("Please select an Absence Request from the list");
            }
            else
            {
                managementAbsent.RejectAbsenceRequest((int)dgvAbsenceRequests.CurrentRow.Cells["id"].Value);
                Employee employee = (Employee)dgvAbsenceRequests.CurrentRow.Cells["Employee"].Value;

                emailHandler.SendMail(employee.employeeEmail, "Your Absence was Rejected",
                $"Dear employee,\n\n" +
                $"Your Absence was denied during the period of  {(DateTime)dgvAbsenceRequests.CurrentRow.Cells["startDate"].Value} to {(DateTime)dgvAbsenceRequests.CurrentRow.Cells["endDate"].Value}\n\n" +
                $"Thank you,\n Media Bazaar");
                MessageBox.Show("The absence was rejected, an email was sent to the Employee");
                RefreshDataGrid();
            }
            
        }
    }
}
