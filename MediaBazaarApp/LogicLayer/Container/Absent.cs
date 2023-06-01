using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class Absent
    {
        public int? Id { get; set; }
        public Employee Employee { get; set; } = new Employee();
        public DateTime StartDate { get; set;  }
        public DateTime EndDate { get; set;  }
        public string? Reason { get;  set; }
        public string status { get; set; }

        public Absent(int? id, DateTime startDate, DateTime endDate, string? reason, string status, Employee employee)
        {
            Id = id;
            StartDate = startDate;
            EndDate = endDate;
            Reason = reason;
            this.status = status;
            this.Employee = employee;
        }

        public Absent()
        {
        }
        public override string ToString()
        {
            return $"id: {Id} | Employee mail: {Employee.employeeEmail} | Start Date: {StartDate} | End Date: {EndDate} | Reason: {Reason} | Status: {status}";
        }
    }
}
