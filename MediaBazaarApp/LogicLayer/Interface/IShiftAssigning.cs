using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using LogicLayer.Container;

namespace LogicLayer.Interface
{
    public interface IShiftAssigning
    {
        public void AddToShift(Schedule schedule);
        public void EditShift(Schedule schedule);
        public void DeleteShift(Schedule schedule);
        public List<Schedule> AssignedEmployees();
        public List<Schedule> ReadShiftsByDate(string date);
    }
}
