using LogicLayer;

namespace MediaBazaarApp
{
    public partial class AdminForm : Form
    {
        private Employee _employee { get; }

        public AdminForm(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            AdminFormWelcomeText.Text = $"Welcome, {_employee.Name}";
            this.Text = $"Media Bazaar - {_employee.EmpDepartment}";

            switch (_employee.EmpDepartment)
            {
                case "Human Resources":
                    btnEmployeeAdmin.Location = new Point(214, 129);
                    btnShiftScheduling.Location = new Point(415, 129);
                    btnStoreAdmin.Hide();
                    btnWarehouseAdmin.Hide();
                    break;
                case "Store Manager":
                    btnEmployeeAdmin.Hide();
                    btnShiftScheduling.Hide();
                    btnStoreAdmin.Location = new Point(315, 129);
                    btnWarehouseAdmin.Hide();
                    break;
                case "Warehouse Manager":
                    btnEmployeeAdmin.Hide();
                    btnShiftScheduling.Hide();
                    btnStoreAdmin.Location = new Point(315, 129);
                    btnWarehouseAdmin.Hide();
                    break;
                default:
                    break;
            }
        }

        private void btnEmployeeAdmin_Click(object sender, EventArgs e)
        {
            Employee_Administration employee_schedulingForm = new Employee_Administration(_employee);
            employee_schedulingForm.Show();
            this.Hide();
        }

        private void btnShiftScheduling_Click(object sender, EventArgs e)
        {
            ShiftScheduling shiftschedulingForm = new ShiftScheduling(_employee);
            shiftschedulingForm.Show();
            this.Hide();
        }

        private void btnStoreAdmin_Click(object sender, EventArgs e)
        {
            StoreManagement storeManagementForm = new StoreManagement(_employee);
            storeManagementForm.Show();
            this.Hide();
        }

        private void btnWarehouseAdmin_Click(object sender, EventArgs e)
        {
            Warehouse warehouseForm = new Warehouse(_employee);
            warehouseForm.Show();
            this.Hide();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}