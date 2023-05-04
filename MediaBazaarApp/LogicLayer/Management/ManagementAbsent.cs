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

        public void AddAbsent(Absent absent)
        {
            _iabsent.AddAbsent(absent);
        }
        public List<Absent> GetAbsentRequest()
        {
            return _iabsent.GetAbsentRequest();
        }
        public void AcceptAbsenceRequest(Absent absent)
        {
            _iabsent.AcceptAbsenceRequest(absent);
        }
        public void RejectAbsenceRequest(Absent absent)
        {
            _iabsent.RejectAbsenceRequest(absent);
        }
    }
}
