using LogicLayer;
using LogicLayer.Management;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataLayer;
using LogicLayer.Interface;
using LogicLayer.Container;

namespace MediaBazaarApp
{
    public partial class UC_AddEmployee : UserControl
    {
        IEmployeeDAL employeeDAL = new DALEmployeeAdministration();
        EmployeeManager employeeManager;
        PasswordTools passwordTools = new PasswordTools();
        private Employee employee;
        private EnumManager enumManager = new EnumManager();

        public UC_AddEmployee()
        {
            InitializeComponent();
            employeeManager = new EmployeeManager(employeeDAL);
        }
        //public string employeeType()
        //{
        //    if (cbxDepartment.Text != "Human Resources")
        //    {
        //        return "Employee";
        //    }
        //    else if(cbxDepartment.Text != "Employee")
        //    {
        //        return "Store Manager";
        //    }
        //    else if (cbxDepartment.Text != "Store Manager")
        //    {
        //        return "WareHouse Manager";
        //    }
        //    else if (cbxDepartment.Text != "WareHouse Manager")
        //    {
        //        return "Human Resources";
        //    }
        //    else
        //    {
        //        return "Admin";
        //    }
        //}
        //private void SendMail()
        //{
        //    try
        //    {
        //        MailMessage message = new MailMessage();
        //        SmtpClient smtp = new SmtpClient();
        //        message.From = new MailAddress("ist.mediabazaar2023@gmail.com");
        //        message.To.Add(new MailAddress(tbxEmpMail.Text));
        //        message.Subject = "Welcome to MediaBazaar!";
        //        message.IsBodyHtml = false;
        //        message.Body = $"Dear {tbxEmpName.Text}, " +
        //                       $"Welcome to MediaBazaar! \n";
        //                       //+ $"These are your login details: Email: {tbxEmpMail.Text} Password: Passw0rd \n" +
        //                       //$"please use it on our website: website here";
        //        smtp.Port = 587;
        //        smtp.Host = "smtp.gmail.com";
        //        smtp.EnableSsl = true;
        //        smtp.UseDefaultCredentials = false;
        //        smtp.Credentials = new NetworkCredential("ist.mediabazaar2023@gmail.com", "OurChosenPassForEmail");
        //        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
        //        smtp.Send(message);
        //        MessageBox.Show("Employee added successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Oops! We ran into a problem: " + ex.Message);
        //    }
        //}
        
        private void ClearEmpFields()
        {
           tbxEmpEmerCont.Text = "";
            tbxEmpAdress.Text = "";
            tbxEmpBSN.Text = "";
            tbxEmpCity.Text = "";
            tbxEmpIban.Text = "";
            tbxEmpMail.Text = "";
            tbxEmpName.Text = "";
            tbxEmpState.Text = "";
            tbxEmpZip.Text = "";
            tbxEmpPhone.Text = "";
            tbxEmpSalary.Text = "";
            tbxEmpCountry.Text = "";
            tbxWorkload.Text = "";
            cbxDepartment.Text = "";
        }

        private void pbNotVisible_Click(object sender, EventArgs e)
        {
            if (tbxPassword.PasswordChar == '*')
            {
                pbVisible.BringToFront();
                tbxPassword.PasswordChar = '\0';
            }
        }

        private void pbVisible_Click(object sender, EventArgs e)
        {
            if (tbxPassword.PasswordChar == '\0')
            {
                pbNotVisible.BringToFront();
                tbxPassword.PasswordChar = '*';
            }
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbxEmpName.Text != String.Empty &&
                    tbxEmpMail.Text != String.Empty &&
                    tbxEmpPhone.Text != String.Empty &&
                    tbxEmpSalary.Text != String.Empty &&
                    tbxEmpBSN.Text != String.Empty || tbxEmpBSN.TextLength < 8 || tbxEmpBSN.TextLength > 9 &&
                    tbxEmpEmerCont.Text != String.Empty &&
                    tbxEmpIban.Text != String.Empty &&
                    tbxEmpCountry.Text != String.Empty &&
                    tbxEmpState.Text != String.Empty &&
                    tbxEmpAdress.Text != String.Empty &&
                    tbxEmpZip.Text != String.Empty &&
                    cbxDepartment.Text != String.Empty &&
                    tbxWorkload.Text != String.Empty)
                {
                    string dutchIbanPattern = @"^NL\s?\d{2}\s?[a-zA-Z]{4}\s?(?:\d\s*){9}\d$";
                    string internationalIbanPattern = @"^[a-zA-Z]{2}\s?(?:\d\s*){13}\d$";
                    Regex dutchIbanregex = new Regex(dutchIbanPattern);
                    Regex internationalIbanregex = new Regex(internationalIbanPattern);
                    if (!dutchIbanregex.IsMatch(tbxEmpIban.Text) && !internationalIbanregex.IsMatch(tbxEmpIban.Text))
                    {
                        throw new Exception("Invalid Iban\nExample: NL12BANK1234567890");
                    }

                    string phonePattern = @"[-\d ]{10,14}";
                    Regex phoneRegex = new Regex(phonePattern);
                    if (!phoneRegex.IsMatch(tbxEmpPhone.Text) && !phoneRegex.IsMatch(tbxEmpEmerCont.Text))
                    {
                        throw new Exception("Invalid phone number\nExample: 0612345678");
                    }

                    if (EmailValidation.IsValidEmail(tbxEmpMail.Text) == false)
                    {
                        throw new Exception("Invalid email\nExample: john.doe@email.com");
                    }

                    string zipcodePattern = @"^[0-9]{4}[a-z,A-Z]{2}$";
                    Regex zipRegex = new Regex(zipcodePattern);
                    if (!zipRegex.IsMatch(tbxEmpZip.Text))
                    {
                        throw new Exception("Invalid Zip Code\nExample: 1234AB");
                    }

                    var hash = PasswordTools.HashPasword(tbxPassword.Text, out var salt);

                    employeeManager.CreateEmployee(tbxEmpMail.Text, hash, Convert.ToHexString(salt), tbxEmpName.Text,
                        Convert.ToInt64(tbxEmpPhone.Text),Convert.ToInt32(tbxEmpSalary.Text), Convert.ToInt64(tbxEmpBSN.Text),
                        Convert.ToInt64(tbxEmpEmerCont.Text), tbxEmpIban.Text, tbxEmpAdress.Text, tbxEmpCountry.Text,
                        tbxEmpState.Text, tbxEmpCity.Text, tbxEmpZip.Text, dtpEmpHiredate.Value, "Hired", cbxDepartment.Text,
                        Convert.ToInt32(tbxWorkload.Text),
                        cbisManager.Checked);
                    //SendMail();
                    ClearEmpFields();
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }
    }
}
