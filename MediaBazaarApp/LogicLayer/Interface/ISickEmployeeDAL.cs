using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Interface
{
    public interface ISickEmployeeDAL
    {
        public void AddSick(Employee employee, DateTime dateTime);
        public List<Employee> ViewAllSickEmployees();
        public List<DateTime> GetAllSickDates();
        public int GetNumEmployeesPerDate(string datesick);
    }
}
