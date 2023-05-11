using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ManagementAbsent : IAbsent
    {
        private IAbsent _iabsent;
        
        public ManagementAbsent(IAbsent iabsent) 
        {
            _iabsent = iabsent;
        }

        public bool AddAbsent(Absent absent)
        {
            bool result = _iabsent.AddAbsent(absent);
            return result;
        }
        public List<Absent> GetAbsentRequest()
        {
            return _iabsent.GetAbsentRequest();
        }
        public List<Absent> GetAbsenceDatesbyEmployee(Employee employee)
        {
            return _iabsent.GetAbsenceDatesbyEmployee(employee);
        }
        public void AcceptAbsenceRequest(int employeeID, DateTime startDate, DateTime endDate, string reason)
        {
            _iabsent.AcceptAbsenceRequest(employeeID, startDate, endDate, reason);
        }
        public void RejectAbsenceRequest(int id)
        {
            _iabsent.RejectAbsenceRequest(id);
        }
    }
}
