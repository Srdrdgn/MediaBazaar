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
        public void AcceptAbsenceRequest(Absent absent);
        public void RejectAbsenceRequest(Absent absent);
    }
}
