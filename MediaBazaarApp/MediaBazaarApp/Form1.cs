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

        private void button4_Click(object sender, EventArgs e)
        {
            Warehouse warehouseForm = new Warehouse(_employee);
            warehouseForm.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            StoreManagement storeManagementForm = new StoreManagement(_employee);
            storeManagementForm.Show();
            this.Hide();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            AdminFormWelcomeText.Text = $"Welcome, {_employee.Name}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Employee_Administration employee_schedulingForm = new Employee_Administration(_employee);
            employee_schedulingForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShiftScheduling shiftschedulingForm = new ShiftScheduling(_employee);
            shiftschedulingForm.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}