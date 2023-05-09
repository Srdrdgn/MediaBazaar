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
            dgvAbsenceRequests.DataSource = managementAbsent.GetAbsentRequest();
            
        }
        private void RefreshDataGrid()
        {
            dgvAbsenceRequests.DataSource = managementAbsent.GetAbsentRequest();
            //dgvEmployees.Columns["EmployeePassword"].Visible = false;
            dgvAbsenceRequests.Update();
            dgvAbsenceRequests.Refresh();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (absent == null)
            {
                MessageBox.Show("Please select an order from the list");
            }
            else
            {
                managementAbsent.AcceptAbsenceRequest((DateTime)dgvAbsenceRequests.CurrentRow.Cells["startDate"].Value, (DateTime)dgvAbsenceRequests.CurrentRow.Cells["endDate"].Value, (string)dgvAbsenceRequests.CurrentRow.Cells["reason"].Value);
                MessageBox.Show("The absence was approved"); //TODO: NULL on the DAL employeeID
                                RefreshDataGrid();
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
                MessageBox.Show("The absence was rejected");
                RefreshDataGrid();
            }
            
        }
    }
}
