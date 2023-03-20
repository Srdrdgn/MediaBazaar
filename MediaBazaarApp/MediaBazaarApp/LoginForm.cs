using LogicLayer.Management;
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
using DataLayer;
using LogicLayer.Interface;
using LogicLayer.Container;

namespace MediaBazaarApp
{
    public partial class LoginForm : Form
    {
        IEmployeeDAL _iEmployee = new DALEmployeeAdministration();
        EmployeeManager employeeManager;
        PasswordTools passwordTools = new PasswordTools();


        public LoginForm()
        {
            InitializeComponent();
            employeeManager = new EmployeeManager(_iEmployee);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            string username = Properties.Settings.Default.Email;
            
            if (username != string.Empty)
            {
                tbEmail.Text = username;
                tbPassword.Select();
                cbRememberMe.Checked = true;
            }

        }

        private void pbNotVisible_Click(object sender, EventArgs e)
        {
            if (tbPassword.PasswordChar == '*')
            {
                pbVisible.BringToFront();
                tbPassword.PasswordChar = '\0';
            }
        }

        private void pbVisible_Click(object sender, EventArgs e)
        {
            if (tbPassword.PasswordChar == '\0')
            {
                pbNotVisible.BringToFront();
                tbPassword.PasswordChar = '*';
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (cbRememberMe.Checked)
            {
                Properties.Settings.Default.Email = tbEmail.Text;
                Properties.Settings.Default.Save();
            }
            else
            {
                Properties.Settings.Default.Reset();
            }

            Employee employee = employeeManager.GetEmployeeByEmail(tbEmail.Text);

            if (employee.employeeEmail == null)
            {
                MessageBox.Show($"No user with the email {tbEmail.Text} exists. \nPlease check your email address and try again.", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool isValid = passwordTools.VerifyPassword(tbPassword.Text, employee.employeePassword, Convert.FromHexString(employee.employeePasswordSalt));

            if (isValid)
            {
                AdminForm adminForm = new AdminForm(employee);
                adminForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show($"The password you entered is incorrect.\nPlease try again.", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void tbPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
