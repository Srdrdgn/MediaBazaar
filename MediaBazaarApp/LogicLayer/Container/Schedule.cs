using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class Schedule
    {
        public int? Id { get; private set; }
        public Employee Employee { get; private set; }
        public string Date { get; private set; }
        public bool Morning { get; private set; }
        public bool Afternoon { get; private set; }
        public bool Evening { get; private set; }
        public object Id1 { get; }
        public List<Employee> LeastWorkingEmployee { get; }
        public DateTime CurrentDate { get; }
       

        public Schedule(int? _id, Employee _employee, string _date, bool _morning, bool _afternoon, bool _evening)
        {
            Employee = _employee;
            Date = _date;
            Morning = _morning;
            Afternoon = _afternoon;
            Evening = _evening;
            Id = _id;
        }

        

        public override string ToString()
        {
            DateTime date = DateTime.ParseExact(Date, "MM/dd/yyyy", CultureInfo.InvariantCulture);
            return $"IdSchedule: {Id}, EmployeeID: {Employee.Id}, EmployeeName: {Employee.Name}, Date: {date.ToString("dd/MM/yyyy")}";
        }
    }
}
