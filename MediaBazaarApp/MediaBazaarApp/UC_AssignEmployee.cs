using DataLayer;
using LogicLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using LogicLayer.Management;
using Syncfusion.Windows.Forms.Chart;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaBazaarApp
{
    public partial class UC_AssignEmployee : UserControl
    {
        IEmployeeDAL _iEmployee = new DALEmployeeAdministration();
        IShiftAssigning _iShiftAssigning = new DALShiftAssigning();
        IAbsent _iAbsent = new AbsentDAL();
        private Employee employee = new Employee();

        public UC_AssignEmployee()
        {
            InitializeComponent();
            EmployeeManager employeeManager = new EmployeeManager(_iEmployee);
            lBListOfEmployees.DataSource = employeeManager.GetAllEmployeesNoManager();
            lBListOfEmployees.DisplayMember = ToString();
            lBListOfEmployees.ClearSelected();
        }

        public static List<DateTime> EachDay(DateTime start, DateTime end, int interval = 1)
        {
            List<DateTime> dates = new List<DateTime>();
            for (DateTime date = start; date <= end; date = date.AddDays(interval))
            {
                dates.Add(date);
            }
            return dates;
        }

        
        

        
            

        private void btnCreate_Click(object sender, EventArgs e)
        {
            ManagementShift managementShift = new(_iShiftAssigning);
            ManagementAbsent managementAbsent = new(_iAbsent);
            var stateuniqueshift = true;
            Nullable<DateTime> nextDay = null;
            Nullable<DateTime> forcheckingDay = null;

            if (lBListOfEmployees.SelectedItem != null)
            {
                Employee employee = (Employee)lBListOfEmployees.SelectedItem;
                List<Schedule> AssignedEmployees = managementShift.AssignedEmployees().Where(x => x.Employee.Id == employee.employeeId).ToList();
                List<DateTime> AbsentAcceptDays = new();
                List<DateTime> NormalDays = new();
                List<DateTime> AvailableDaysToSchedule = new();
                string AvailbaleDayToSchedule = null;

                if (cKMorning.Checked != false || cKAfternoon.Checked != false || cKEvening.Checked != false)
                {
                    string dateselected = "";
                    bool morning = cKMorning.Checked;
                    bool afternoon = cKAfternoon.Checked;
                    bool evening = cKEvening.Checked;


                    if (cKCalendar.Checked)
                    {
                        SelectionRange selectionRange = monthCalendar.SelectionRange;
                        foreach (DateTime day in EachDay(selectionRange.Start, selectionRange.End))
                        {
                            dateselected = day.ToString("yyyy-MM-dd");
                            Schedule schedule = new Schedule(null, employee, dateselected, morning, afternoon, evening);

                            if (AssignedEmployees.Any(o => o.Date == day.ToString("MM/dd/yyyy")))
                            {
                                MessageBox.Show($"This employee is already assigned on this date: {day.ToString("dd/MM/yyyy")}!");
                            }
                            else
                            {
                                NormalDays.Add(day);
                            }
                        }

                        foreach (var item in managementAbsent.GetAbsenceDatesbyEmployee(employee))
                        {
                            foreach (DateTime absentday in EachDay(item.StartDate, item.EndDate))
                            {
                                foreach (DateTime days in EachDay(selectionRange.Start, selectionRange.End))
                                {
                                    if (absentday == days)
                                    {
                                        AbsentAcceptDays.Add(absentday);
                                        break;
                                    }
                                }
                            }
                        }

                        AvailableDaysToSchedule = NormalDays.Except(AbsentAcceptDays).ToList();
                        foreach (var item in AbsentAcceptDays)
                        {
                            MessageBox.Show($"This employee is absent on this date: {item.ToString("dd/MM/yyyy")}!");
                        }
                        foreach (var item in AvailableDaysToSchedule)
                        {
                            string dateselectedschedulerange = item.ToString("yyyy-MM-dd");
                            Schedule schedule = new Schedule(null, employee, dateselectedschedulerange, morning, afternoon, evening);
                            managementShift.AddToShift(schedule);
                            MessageBox.Show($"Successfully added to shift {employee.Name} on date {item.ToString("dd/MM/yyyy")}");
                        }
                    }
                    else
                    {
                        dateselected = dTAssignSchedule.Value.ToString("yyyy-MM-dd");
                        Schedule schedule = new Schedule(null, employee, dateselected, morning, afternoon, evening);

                        foreach (var item in managementAbsent.GetAbsenceDatesbyEmployee(employee))
                        {
                            foreach (DateTime absentday in EachDay(item.StartDate, item.EndDate))
                            {
                                AbsentAcceptDays.Add(absentday);
                            }
                        }

                        AvailbaleDayToSchedule = dateselected;

                        if (AbsentAcceptDays.Contains(Convert.ToDateTime(AvailbaleDayToSchedule)))
                        {
                            DateTime date = DateTime.ParseExact(AvailbaleDayToSchedule, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                            MessageBox.Show($"This employee is absent on this date: {date.ToString("dd/MM/yyyy")}!");
                        }

                        if (!AbsentAcceptDays.Contains(Convert.ToDateTime(AvailbaleDayToSchedule)))
                        {
                            string dateselectedschedulerange = AvailbaleDayToSchedule;
                            Schedule anotherschedule = new Schedule(null, employee, dateselectedschedulerange, morning, afternoon, evening);
                            managementShift.AddToShift(anotherschedule);
                            MessageBox.Show($"Successfully added to shift {employee.Name} on date {dTAssignSchedule.Value.ToString("dd/MM/yyyy")}");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("You did not selected any shifts!");
                }
            }
            else
            {
                MessageBox.Show("You have not selected any employees!");
            }
        }

        private void cKCalendar_CheckedChanged(object sender, EventArgs e)
        {
            if (cKCalendar.Checked)
            {
                monthCalendar.Visible = true;
                dTAssignSchedule.Visible = false;
            }
            else
            {
                monthCalendar.Visible = false;
                dTAssignSchedule.Visible = true;
            }
        }
    }
}

