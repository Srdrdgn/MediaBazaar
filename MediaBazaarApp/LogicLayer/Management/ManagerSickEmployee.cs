using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ManagerSickEmployee : ISickEmployeeDAL
    {
        private ISickEmployeeDAL iSickEmployee;

        public ManagerSickEmployee(ISickEmployeeDAL _iSickEmployee)
        {
             iSickEmployee = _iSickEmployee;
        }

        public void AddSick(Employee employee, DateTime dateTime)
        {
            iSickEmployee.AddSick(employee, dateTime);
        }

        public List<Employee> ViewAllSickEmployees()
        {
            return iSickEmployee.ViewAllSickEmployees();
        }

        public List<DateTime> GetAllSickDates()
        {
            return iSickEmployee.GetAllSickDates();
        }

        public int GetNumEmployeesPerDate(string datesick)
        {
            return iSickEmployee.GetNumEmployeesPerDate(datesick);
        }
    }
}
