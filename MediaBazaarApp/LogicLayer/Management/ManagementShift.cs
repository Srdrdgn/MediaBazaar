using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ManagementShift
    {
        private IShiftAssigning shiftAssigning;

        public ManagementShift(IShiftAssigning _shiftAssigning)
        {
            shiftAssigning = _shiftAssigning;
        }

         

    }
}
