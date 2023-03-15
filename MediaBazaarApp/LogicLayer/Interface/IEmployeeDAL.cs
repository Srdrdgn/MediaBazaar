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
        public void CreateEmployee(Employee employee);
        public void UpdateEmployee(Employee emp);
        public void UpdateEmpStatus(Employee employee);
        public void DeleteEmployee(Employee employee);
    }
}
