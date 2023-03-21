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
using System.Net.Mail;
using System.Net;

namespace MediaBazaarApp
{
    public partial class LoginForm : Form
    {
        IEmployeeDAL _iEmployee = new DALEmployeeAdministration();
        EmployeeManager employeeManager;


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

            if (employee.EmpDepartment == "Employee")
            {
                MessageBox.Show($"You are a normal employee.\nPlease refer to the company website to see your schedule.", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool isValid = PasswordTools.VerifyPassword(tbPassword.Text, employee.employeePassword, Convert.FromHexString(employee.employeePasswordSalt));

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

        private void linkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Random random = new Random();
            string verifyCode = random.Next(1, 999999).ToString();

            MailMessage message = new MailMessage();
            message.From = new MailAddress("ist.mediabazaar2023@gmail.com");
            message.To.Add(new MailAddress(tbEmail.Text));
            message.Subject = "Welcome to MediaBazaar!";
            message.IsBodyHtml = false;
            message.Body = $"Your Verification code is \n {verifyCode}";

            SmtpClient client = new SmtpClient()
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential()
                {
                    UserName = "ist.mediabazaar2023@gmail.com",
                    Password = "qamuuvoluxdmvbym"
                }
            };

            try
            {
                client.Send(message);
                MessageBox.Show("Please check your email for your verification code");
                ForgotPasswordForm forgotPasswordForm = new ForgotPasswordForm(verifyCode, tbEmail.Text);
                forgotPasswordForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }
    }
}
