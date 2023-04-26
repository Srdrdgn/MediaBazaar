using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class Absent
    {
        public int Id { get; }
        public Employee Employee { get; }
        public string StartDate { get; }
        public string EndDate { get; }
        public string Reason { get; }

        public Absent(int id, Employee employee, string startDate, string endDate, string reason)
        {
            Id = id;
            Employee = employee;
            StartDate = startDate;
            EndDate = endDate;
            Reason = reason;
        }
    }
}
