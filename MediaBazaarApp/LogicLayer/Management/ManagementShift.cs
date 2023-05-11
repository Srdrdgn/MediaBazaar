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
        private IEmployeeDAL _employeeDAL;


        public ManagementShift(IShiftAssigning _shiftAssigning, IEmployeeDAL employeeDAL)
        {
            shiftAssigning = _shiftAssigning;
            _employeeDAL = employeeDAL;
        }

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

        //public bool AutoSchedule(string date, bool morning, bool afternoon, bool evening)
        //{

        //    try
        //    {
        //        EmployeeManager employeeManager = new EmployeeManager(_employeeDAL);
        //        List<Employee> employees = new List<Employee>();

        //        employees = employeeManager.GetLeastWorkingEmployees();

        //        foreach (Employee e in employees)
        //        {
        //            Schedule newShift = new Schedule(null, e, date, morning, afternoon, evening);
        //            shiftAssigning.AddToShift(newShift);
        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }

        //}


        public bool AutoSchedule(string selectedDate, bool isMorning, bool isAfternoon, bool isEvening, int numEmployees)
        {
            try
            {
                EmployeeManager employeeManager = new EmployeeManager(_employeeDAL);
                List<Employee> employees = new List<Employee>();

                //employees = employeeManager.GetLeastWorkingEmployees();

                int shiftCount = 0;

                foreach (Employee employee in employees)
                {
                    Schedule newShift = new Schedule(null, employee, selectedDate, isMorning, isAfternoon, isEvening);
                    shiftAssigning.AddToShift(newShift);
                    shiftCount++;

                    if (shiftCount >= numEmployees)
                    {
                        break;
                    }
                }

                return shiftCount > 0;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
