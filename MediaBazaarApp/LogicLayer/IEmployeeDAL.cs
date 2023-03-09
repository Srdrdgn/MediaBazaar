using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IEmployeeDAL 
    {
         List<Employee> GetAllEmployees();
         void CreateEmployee(Employee employee);
         void UpdateEmployee(Employee employee);
         void UpdateEmpStatus(Employee employee);
         void DeleteEmployee(Employee employee);
    }
}
