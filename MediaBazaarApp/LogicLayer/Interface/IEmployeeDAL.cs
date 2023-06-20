using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Interface
{
    public interface IEmployeeDAL
    {
        public List<Employee> GetAllEmployees();
        public Employee GetEmployeeByEmail(string email);
        public void CreateEmployee(string email, string password, string passwordSalt, string empName, string phone, int salary, long bsn, string emerCont, string iban, string adress, string country, string state, string city, string zipcode, DateTime? HireDate, string status, string department, int workLoad, bool isManager);
        public void UpdateEmployee(Employee employee);
        public bool UpdateEmployeeDetails(int id, string phone, string emergencyContact, string address, string zipcode, string city, string state, string country);
        public void UpdateEmpStatus(Employee employee);
        public void DeleteEmployee(Employee employee);
        public void UpdatePassword(string email, string password, string passwordSalt);
        public List<Employee> GetAllEmployeesNoManager();
        public Employee[] GetAllHRManagers();
        public List<Employee> GetLeastWorkingEmployees();
        public List<Employee> GetEmployees(List<int> IDs);
        public Employee GetEmployee(int id);
        //public Employee GetActiveEmployees(string employeeStatus);

    }
}
