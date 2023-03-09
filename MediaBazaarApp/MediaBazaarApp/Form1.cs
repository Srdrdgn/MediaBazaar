namespace MediaBazaarApp
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Warehouse warehouseForm = new Warehouse();
            warehouseForm.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            StoreManagement storeManagementForm = new StoreManagement();
            storeManagementForm.Show();
            this.Hide();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Employee_Administration employee_schedulingForm = new Employee_Administration();
            employee_schedulingForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShiftScheduling shiftschedulingForm = new ShiftScheduling();
            shiftschedulingForm.Show();
            this.Hide();
        }
    }
}