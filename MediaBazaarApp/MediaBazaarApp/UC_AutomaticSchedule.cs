using DataLayer;
using LogicLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using LogicLayer.Management;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazaarApp
{
    public partial class UC_AutomaticSchedule : UserControl
    {
        IEmployeeDAL _employeeDAL = new DALEmployeeAdministration();
        EmployeeManager employeeManager;
        IShiftAssigning _shiftAssigning = new DALShiftAssigning();
        ManagementShift shiftManager;
        IAbsent _absentDAL = new AbsentDAL();
        ManagementAbsent absentManager;
        private NumericUpDown[,] numericUpDownArray = new NumericUpDown[7,3];


        public UC_AutomaticSchedule()
        {
            InitializeComponent();
            employeeManager = new EmployeeManager(_employeeDAL);
            shiftManager = new ManagementShift(_shiftAssigning, _employeeDAL, _absentDAL);
            absentManager = new ManagementAbsent(_absentDAL);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            int numberOfWeeks = (int)numericWeeks.Value;
            string startDate = DTscheduleFrom.Value.ToString("yyyy-MM-dd");
            bool isSuccess = false;


            DateTime date = DateTime.Parse(startDate);
            int daysUntilMonday = ((int)date.DayOfWeek - 1 + 7) % 7;
            DateTime firstMonday = date.AddDays(-daysUntilMonday);

            int scheduledCount = 0;

            for (int week = 0; week < numberOfWeeks; week++)
            {
                for (int dayOfWeek = 0; dayOfWeek < 7; dayOfWeek++)
                {
                    for (int slot = 0; slot < 3; slot++)
                    {
                        for (int shift = 0; shift < GetNumEmployeesForSlotAndShift(slot, dayOfWeek); shift++)
                        {
                            bool isMorning = slot == 0;
                            bool isAfternoon = slot == 1;
                            bool isEvening = slot == 2;

                            int numberAllowed = GetNumEmployeesForSlotAndShift(slot, dayOfWeek);

                            if (numberAllowed <= employeeManager.GetLeastWorkingEmployees().Count)
                            {
                                string dateString = firstMonday.AddDays(dayOfWeek).ToString("yyyy-MM-dd");

                                if (shiftManager.AutoSchedule(dateString, isMorning, isAfternoon, isEvening, numberAllowed))
                                {
                                    scheduledCount++;
                                    isSuccess = true;
                                    break;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Error, Not enough workers available to assign!");
                                break;
                            }
                        }
                    }
                }
                if (isSuccess)
                {
                    MessageBox.Show($"Employees got assigned to the selected shifts successfully!");
                }
                else
                {
                    MessageBox.Show($"No employees got assigned");
                }

                firstMonday = firstMonday.AddDays(7);
            }

        }


        //private void button1_Click(object sender, EventArgs e)
        //{
        //    int numWeeks = (int)numericWeeks.Value;
        //    string selectedDate = DTscheduleFrom.Value.ToString("yyyy-MM-dd");
        //    int numEmployees = GetNumEmployeesForSlotAndShift(0, 0);

        //    for (int week = 0; week < numWeeks; week++)
        //    {
        //        for (int shift = 0; shift < 7; shift++)
        //        {
        //            for (int slot = 0; slot < 3; slot++)
        //            {
        //                bool isMorning = slot == 0;
        //                bool isAfternoon = slot == 1;
        //                bool isEvening = slot == 2;

        //                List<Schedule> schedules = shiftManager.AutoSchedule(selectedDate, isMorning, isAfternoon, isEvening, numEmployees);
        //                foreach (Schedule newShift in schedules)
        //                {
        //                    shiftManager.AddToShift(newShift);
        //                }
        //                return;
        //                MessageBox.Show($"Successfully assigned {numEmployees} employees to the selected shifts for the selected date!");
        //            }
        //        }
        //    }
        //    MessageBox.Show("The employees got assigned to the selected shifts for the selected dates successfully!");
        //}

        private int GetNumEmployeesForSlotAndShift(int slot, int shift)
        {
            string controlName = string.Format("numericUpDown{0}{0}", slot, shift);
            string[] timeOfDayLookup = new string[] { "Morning", "Evening", "Afternoon" };
            string[] dayOfWeekLookup = new string[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

            NumericUpDown numericUpDown = FindNumericUpDownControl(this, dayOfWeekLookup[shift], timeOfDayLookup[slot]);

            if (numericUpDown != null)
            {
                int numEmployees = (int)numericUpDown.Value;
                return numEmployees;
            }
            else
            {
                throw new InvalidOperationException($"'{controlName}' not found.");
            }
        }

        private NumericUpDown FindNumericUpDownControl(Control control, string dayOfWeek, string timeOfDay)
        {
            foreach (Control c in control.Controls)
            {
                if (c is NumericUpDown numericUpDown)
                {
                    if (c.Name.ToString() == $"numeric{dayOfWeek}{timeOfDay}")
                    {
                        return numericUpDown;
                    }

                }
                else if (c.HasChildren)
                {
                    NumericUpDown result = FindNumericUpDownControl(c, dayOfWeek, timeOfDay);
                    if (result != null)
                        return result;
                }
            }
            return null;
        }





        private void numericNumberOfEmployees_ValueChanged(object sender, EventArgs e)
        {

        }

        private void UC_AutomaticSchedule_Load(object sender, EventArgs e)
        {
            numericUpDownArray[0, 0] = numericMondayMorning;
            numericUpDownArray[0, 1] = numericMondayAfternoon;
            numericUpDownArray[0, 2] = numericMondayEvening;
            numericUpDownArray[1, 0] = numericTuesdayMorning;
            numericUpDownArray[1, 1] = numericTuesdayAfternoon;
            numericUpDownArray[1, 2] = numericTuesdayEvening;
            numericUpDownArray[2, 0] = numericWednesdayMorning;
            numericUpDownArray[2, 1] = numericWednesdayAfternoon;
            numericUpDownArray[2, 2] = numericWednesdayEvening;
            numericUpDownArray[3, 0] = numericThursdayMorning;
            numericUpDownArray[3, 1] = numericThursdayAfternoon;
            numericUpDownArray[3, 2] = numericThursdayEvening;
            numericUpDownArray[4, 0] = numericFridayMorning;
            numericUpDownArray[4, 1] = numericFridayAfternoon;
            numericUpDownArray[4, 2] = numericFridayEvening;
            numericUpDownArray[5, 0] = numericSaturdayMorning;
            numericUpDownArray[5, 1] = numericSaturdayAfternoon;
            numericUpDownArray[5, 2] = numericSaturdayEvening;
            numericUpDownArray[6, 0] = numericSundayMorning;
            numericUpDownArray[6, 1] = numericSundayAfternoon;
            numericUpDownArray[6, 2] = numericSundayEvening;

        }

        private void numericSundayEvening_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
