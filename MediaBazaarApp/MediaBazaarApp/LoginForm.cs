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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            string username = Properties.Settings.Default.Username;

            if (username != string.Empty)
            {
                tbUsername.Text = username;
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
                Properties.Settings.Default.Username = tbUsername.Text;
                Properties.Settings.Default.Save();
            }
            else
            {
                Properties.Settings.Default.Reset();
            }
        }
    }
}
