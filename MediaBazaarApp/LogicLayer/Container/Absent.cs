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
        public Employee Employee { get; set; } = new();
        public DateTime StartDate { get; set;  }
        public DateTime EndDate { get; set;  }
        public string? Reason { get;  set; }
        public string status { get; set; }

        public Absent(int? id, Employee employee, DateTime startDate, DateTime endDate, string? reason, string status)
        {
            Id = id;
            Employee = employee;
            StartDate = startDate;
            EndDate = endDate;
            Reason = reason;
            this.status = status;
        }

        public Absent()
        {
        }
    }
}
