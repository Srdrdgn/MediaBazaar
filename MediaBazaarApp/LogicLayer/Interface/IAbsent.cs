using LogicLayer.Container;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Interface
{
    public interface IAbsent
    {
        public bool AddAbsent(Absent absent);
        public List<Absent> GetAbsentRequest();
        public List<Absent> GetAbsenceDatesbyEmployee(Employee employee);
        public void AcceptAbsenceRequest(int employeeID, DateTime startDate, DateTime endDate, string reason);
        public void RejectAbsenceRequest(int id);
    }
}
