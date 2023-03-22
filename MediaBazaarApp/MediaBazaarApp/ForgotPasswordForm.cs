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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazaarApp
{
    public partial class ForgotPasswordForm : Form
    {
        private string _verifyCode;
        private string _email;

        IEmployeeDAL _iEmployee = new DALEmployeeAdministration();
        EmployeeManager employeeManager;

        public ForgotPasswordForm(string verifyCode, string email)
        {
            InitializeComponent();
            employeeManager = new EmployeeManager(_iEmployee);
            _verifyCode = verifyCode;
            _email = email;
        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {

        }




        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (tbVerificationCode.Text == "" || tbPassword.Text == "" || tbConfirmPassword.Text == "")
            {
                MessageBox.Show($"Please fill in all fields.", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;                
            }

            if (tbPassword.Text != tbConfirmPassword.Text)
            {
                MessageBox.Show($"The password and confirmation password do not match.\nPlease make sure that both passwords match", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tbVerificationCode.Text == _verifyCode)
            {
                var hash = PasswordTools.HashPasword(tbPassword.Text, out var salt);

                try
                {
                    employeeManager.UpdatePassword(_email, hash, Convert.ToHexString(salt));
                    MessageBox.Show("Password has successfully been changed.");
                    LoginForm loginForm = new LoginForm();
                    loginForm.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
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

        private void pbConfirm1_Click(object sender, EventArgs e)
        {
            if (tbConfirmPassword.PasswordChar == '*')
            {
                pbConfirm2.BringToFront();
                tbConfirmPassword.PasswordChar = '\0';
            }
        }

        private void pbConfirm2_Click(object sender, EventArgs e)
        {
            if (tbConfirmPassword.PasswordChar == '\0')
            {
                pbConfirm1.BringToFront();
                tbConfirmPassword.PasswordChar = '*';
            }
        }
    }
}
