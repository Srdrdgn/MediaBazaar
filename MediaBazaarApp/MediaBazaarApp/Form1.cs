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
    }
}