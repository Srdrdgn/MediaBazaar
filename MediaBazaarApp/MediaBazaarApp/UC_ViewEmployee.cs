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
    public partial class UC_ViewEmployee : UserControl
    {
        public EmployeeManager employeeManager = new EmployeeManager();
        public UC_ViewEmployee()
        {
            InitializeComponent();
        }
        private void RefreshDataGrid()
        {
            dgvEmployees.DataSource = employeeManager.GetAllEmployees();
            dgvEmployees.Columns["EmployeePassword"].Visible = false;
            dgvEmployees.Update();
            dgvEmployees.Refresh();
        }

        private void UC_ViewEmployee_Load(object sender, EventArgs e)
        {
            //List<Employee> employees = employeeManager.GetEmployees(); 
            dgvEmployees.DataSource = employeeManager.GetAllEmployees();
            
        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
