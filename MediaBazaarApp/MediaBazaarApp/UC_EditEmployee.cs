using DataLayer;
using LogicLayer;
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
    public partial class UC_EditEmployee : UserControl
    {
        IEmployeeDAL employeeDAL = new DALEmployeeAdministration();
        EmployeeManager employeeManager;
        private Employee employeeEditSelected = new Employee();
        public UC_EditEmployee()
        {
            InitializeComponent();
            employeeManager = new EmployeeManager(employeeDAL);
        }

        private void UC_EditEmployee_Load(object sender, EventArgs e)
        {
            List<Employee> employees = employeeManager.GetAllEmployees();
            foreach (Employee em in employees)
            {
                lbxEmployeeList.Items.Add(em);
            }
        }
        private void RefreshEmpList()
        {
            lbxEmployeeList.Items.Clear();
            List<Employee> employees = employeeManager.GetAllEmployees();
            foreach (Employee em in employees)
            {
                lbxEmployeeList.Items.Add(em);
            }
        }
        private void ClearEmpFields()
        {
            tbxUpdateEmerCont.Text = "";
            tbxUpdateEmpAdress.Text = "";
            tbxUpdateEmpBSN.Text = "";
            tbxUpdateEmpCity.Text = "";
            tbxUpdateEmpIban.Text = "";
            tbxUpdateEmpMail.Text = "";
            tbxUpdateEmpName.Text = "";
            tbxUpdateEmpState.Text = "";
            tbxUpdateEmpZip.Text = "";
            tbxUpdatePhone.Text = "";
            tbxUpdateEmpSalary.Text = "";
            tbxUpdateEmpCountry.Text = "";
            tbxEditEmpWorkLoad.Text = "";
            cbxEditEmpDepartment.Text = "";
        }
        private Employee SelectEmployeeEdit() 
        {
            Employee employee;
            object selectedEmployee = lbxEmployeeList.SelectedItem;
            employee = (Employee)selectedEmployee;
            return employee;
        }
        private void btnUpdateEmp_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbxUpdateEmerCont.Text != String.Empty &&
                    tbxUpdateEmpAdress.Text != String.Empty &&
                    tbxUpdateEmpBSN.Text != String.Empty &&
                    tbxUpdateEmpCity.Text != String.Empty &&
                    tbxUpdateEmpCountry.Text != String.Empty &&
                    tbxUpdateEmpIban.Text != String.Empty &&
                    tbxUpdateEmpMail.Text != String.Empty &&
                    tbxUpdateEmpName.Text != String.Empty &&
                    tbxUpdateEmpSalary.Text != String.Empty &&
                    tbxUpdateEmpState.Text != String.Empty &&
                    tbxUpdateEmpZip.Text != String.Empty &&
                    tbxUpdatePhone.Text != String.Empty &&
                    cbxEditEmpDepartment.Text != String.Empty &&
                    tbxEditEmpWorkLoad.Text != String.Empty)
                {
                    employeeEditSelected.emergencyCont = Convert.ToInt64(tbxUpdateEmerCont.Text);
                    employeeEditSelected.Address = tbxUpdateEmpAdress.Text;
                    employeeEditSelected.BSN = Convert.ToInt64(tbxUpdateEmpBSN.Text);
                    employeeEditSelected.City = tbxUpdateEmpCity.Text;
                    employeeEditSelected.Country = tbxUpdateEmpCountry.Text;
                    employeeEditSelected.EmployeeIBAN = tbxUpdateEmpIban.Text;

                    if (EmailValidation.IsValidEmail(tbxUpdateEmpMail.Text) == true)
                    {
                        employeeEditSelected.employeeEmail = tbxUpdateEmpMail.Text;
                    }
                    else
                    {
                        throw new Exception("Invalid Email");
                    }

                    if (employeeEditSelected.HireDate == null)
                    {
                        employeeEditSelected.HireDate = dtpUpdateHireDate.Value;
                    }

                    employeeEditSelected.name = tbxUpdateEmpName.Text;
                    employeeEditSelected.Salary = Convert.ToInt32(tbxUpdateEmpSalary.Text);
                    employeeEditSelected.State = tbxUpdateEmpState.Text;
                    employeeEditSelected.Zipcode = tbxUpdateEmpZip.Text;
                    employeeEditSelected.Phone = Convert.ToInt64(tbxUpdatePhone.Text);
                    employeeEditSelected.EmpDepartment = cbxEditEmpDepartment.Text;
                    employeeEditSelected.WorkLoad = Convert.ToInt32(tbxEditEmpWorkLoad.Text);
                    employeeEditSelected.isManager = cbisManager.Checked;

                    employeeManager.UpdateEmployee(employeeEditSelected);
                    ClearEmpFields();
                    RefreshEmpList();
                }
                else
                {
                    MessageBox.Show("Please fill in all fields");
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            try
            {
                employeeEditSelected = SelectEmployeeEdit();
                if (employeeEditSelected == null)
                {

                    MessageBox.Show("Please select an employee from the list");

                }
                else
                {
                    if (employeeEditSelected.EmployeeStatus != "Active")
                    {
                        employeeEditSelected.EmployeeStatus = "Active";
                        employeeManager.UpdateEmpStatus(employeeEditSelected);
                    }
                    else
                    {
                        employeeEditSelected.EmployeeStatus = "Inactive";
                        employeeManager.UpdateEmpStatus(employeeEditSelected);
                    }
                }
                RefreshEmpList();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnFireEmp_Click(object sender, EventArgs e)
        {
            try
            {
                if (employeeEditSelected == null)
                {

                }
                else
                {
                    employeeEditSelected = SelectEmployeeEdit();
                    employeeEditSelected.EmployeeStatus = "Fired";
                    employeeManager.UpdateEmpStatus(employeeEditSelected);
                }
               
                RefreshEmpList();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnRemoveEmployee_Click(object sender, EventArgs e)
        {
            Employee employee = SelectEmployeeEdit();
            if (employee != null)
            {
                string message = "Are you sure you want to delete this Employee?";
                string title = "Delete Employee";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                MessageBoxIcon icon = MessageBoxIcon.Warning;
                DialogResult result = MessageBox.Show(message, title, buttons, icon);
                if (result == DialogResult.Yes)
                {
                    employeeManager.DeleteEmployee(employee);
                    RefreshEmpList();
                    ClearEmpFields();
                }
            }
        }

        private void lbxEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            employeeEditSelected = SelectEmployeeEdit();
            tbxUpdateEmpAdress.Text = employeeEditSelected.Address;
            tbxUpdateEmpBSN.Text = employeeEditSelected.BSN.ToString();
            tbxUpdateEmpCity.Text = employeeEditSelected.City;
            tbxUpdateEmpCountry.Text = employeeEditSelected.Country;
            tbxUpdateEmpIban.Text = employeeEditSelected.EmployeeIBAN;
            tbxUpdateEmpMail.Text = employeeEditSelected.employeeEmail;
            tbxUpdateEmpName.Text = employeeEditSelected.name;
            tbxUpdateEmpSalary.Text = employeeEditSelected.Salary.ToString();
            tbxUpdateEmpState.Text = employeeEditSelected.State;
            tbxUpdateEmpZip.Text = employeeEditSelected.Zipcode;
            tbxUpdatePhone.Text = employeeEditSelected.Phone.ToString();
            tbxUpdateEmerCont.Text = employeeEditSelected.emergencyCont.ToString();
            cbxEditEmpDepartment.Text = employeeEditSelected.EmpDepartment;
            tbxEditEmpWorkLoad.Text = employeeEditSelected.WorkLoad.ToString();
            cbisManager.Checked = employeeEditSelected.isManager;
        }

        private void btnEditFilter_Click(object sender, EventArgs e)
        {
            lbxEmployeeList.Items.Clear();

            List<Employee> employees = employeeManager.GetAllEmployees();
            string filter;

            foreach (Employee em in employees)
            {
                filter = "";
                filter = $"{em}";

                if (filter.Contains(tbxEditSearch.Text, StringComparison.OrdinalIgnoreCase))
                {
                    lbxEmployeeList.Items.Add(em);
                }
            }
        }
    }
}
