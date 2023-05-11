using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class EmployeeManager 
    {
        
        private IEmployeeDAL employeeDAL;

        public EmployeeManager(IEmployeeDAL employeeDAL)
        {
            this.employeeDAL = employeeDAL;
        }

        //public EmployeeManager()
        //{
        //}

        public List<Employee> GetAllEmployees()
        {
            return employeeDAL.GetAllEmployees();
        }

        public List<Employee> GetAllEmployeesNoManager()
        {
            return employeeDAL.GetAllEmployeesNoManager();
        }

        public Employee GetEmployeeByEmail(string email)
        {
            return employeeDAL.GetEmployeeByEmail(email);
        }

        public void CreateEmployee(string email, string password, string passwordSalt, string empName, string phone, int salary, long bsn, string emerCont, string iban, string adress, string country, string state, string city, string zipcode, DateTime? HireDate, string status, string department, int workLoad, bool isManager)
        {
            //employeeDAL.CreateEmployee(email, password, passwordSalt, empName, phone, salary, bsn, emerCont, iban, adress, country, state, city, zipcode, HireDate, status, department, workLoad, isManager);
        }
        public void UpdateEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new Exception("Please select an employee first");
            }
            else
            {
                employeeDAL.UpdateEmployee(employee);
            }
        }

        public bool UpdateEmployeeDetails(int id, string phone, string emergencyContact, string address, string zipcode, string city, string state, string country)
        {
            if (employeeDAL.UpdateEmployeeDetails(id, phone, emergencyContact, address, zipcode, city, state, country))
            {
                return true;
            }
            return false;
        }

        public void UpdateEmpStatus(Employee employee)
        {
            if (employee == null)
            {
                throw new Exception("Please select an employee first");
            }
            else
            {
                employeeDAL.UpdateEmpStatus(employee);
            }
        }
        public void DeleteEmployee(Employee employee)
        {
            employeeDAL.DeleteEmployee(employee);
        }

        public void UpdatePassword(string email, string password, string passwordSalt)
        {
            employeeDAL.UpdatePassword(email, password, passwordSalt);
        }

        //public List<Employee> GetLeastWorkingEmployees()
        //{
        //    //List<Employee> employee = employeeDAL.GetLeastWorkingEmployees();
        //    //return employee;

        //    return employeeDAL.GetLeastWorkingEmployees();
        //}
        //public List<Employee> GetEmployees(List<int> IDs)
        //{
        //    List<Employee> employees = employeeDAL.GetEmployees(IDs);
        //    return employees;
        //}
        //public Employee GetEmployee(int id)
        //{
        //    Employee employee = employeeDAL.GetEmployee(id);
        //    return employee;
        //}

    }
}
