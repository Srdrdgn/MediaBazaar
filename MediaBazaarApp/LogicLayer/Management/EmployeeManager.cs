using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public EmployeeManager()
        {
        }

        public List<Employee> GetAllEmployees()
        {
            return employeeDAL.GetAllEmployees();
        }

        public void CreateEmployee(string email, string password, string empName, string type, long phone, int salary, long bsn, long emerCont, string iban, string adress, string country, string state, string city, string zipcode, DateTime? HireDate, string status, string department, int workLoad)
        {
            employeeDAL.CreateEmployee(empName, email, password, type, phone, salary, bsn, emerCont, iban, adress, country, state, city, zipcode, HireDate, status, department, workLoad);
            /*bool result =*/
            //return result;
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
    }
}
