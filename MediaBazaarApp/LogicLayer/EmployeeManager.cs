using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class EmployeeManager : IEmployeeDAL
    {
        
        public void CreateEmployee(Employee employee)
        {
            //employeeRepository.GetEmpByBSN(employee.BSN, employee.employeeEmail);
            if (employee == null)
            {
                //employeeRepository.CreateEmployee(employee);
            }
            else
            {
                throw new Exception("this BSN is already taken");
            }
        }

        public void DeleteEmployee(Employee employee)
        {
            //employeeRepository.DeleteEmployee(employee);
        }

        public List<Employee> GetAllEmployees()
        {
            //return employeeRepository.GetEmployees();
            List<Employee> employees = new List<Employee>();
            return employees ;
        }

        public void UpdateEmployee(Employee employee)
        {
            //if (employee == null)
            //{
            //    throw new Exception("Please select an employee first");
            //}
            //else
            //{
            //    employeeRepository.UpdateEmp(employee);
            //}
        }

        public void UpdateEmpStatus(Employee employee)
        {
            //if (employee == null)
            //{
            //    throw new Exception("Please select an employee first");
            //}
            //else
            //{
            //    employeeRepository.UpdateStatus(employee);
            //}
        }
    }
}
