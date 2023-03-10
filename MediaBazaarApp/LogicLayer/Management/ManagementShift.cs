using LogicLayer.Container;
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

        public void AddShift(Schedule schedule)
        {
            try
            {
                shiftAssigning.AddToShift(schedule);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Schedule> ListAssignedEmployees()
        {
            try
            {
                return shiftAssigning.AssignedEmployees();
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
