using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ManagementShift : IShiftAssigning
    {
        private IShiftAssigning shiftAssigning;

        public ManagementShift(IShiftAssigning _shiftAssigning)
        {
            shiftAssigning = _shiftAssigning;
        }

        public void AddToShift(Schedule schedule)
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

        public void DeleteShift(Schedule schedule)
        {
            try
            {
                shiftAssigning.DeleteShift(schedule);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void EditShift(Schedule schedule)
        {
            try
            {
                shiftAssigning.EditShift(schedule);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Schedule> AssignedEmployees()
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
