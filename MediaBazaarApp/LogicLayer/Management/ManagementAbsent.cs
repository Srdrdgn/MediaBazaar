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
    }
}
