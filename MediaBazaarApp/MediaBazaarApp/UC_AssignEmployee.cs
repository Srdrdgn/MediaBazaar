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
    public partial class UC_AssignEmployee : UserControl
    {
        IEmployeeDAL _iEmployee = new DALEmployeeAdministration();
        IShiftAssigning _iShiftAssigning = new DALShiftAssigning();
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
            var stateuniqueshift = true;

            if (lBListOfEmployees.SelectedItem != null)
            {
                Employee employee = (Employee)lBListOfEmployees.SelectedItem;
                List<Schedule> AssignedEmployees = managementShift.AssignedEmployees().Where(x => x.Employee.Id == employee.employeeId).ToList();


                if (cKMorning.Checked != false || cKAfternoon.Checked != false || cKEvening.Checked != false)
                {
                    string dateselected = "";
                    bool morning = cKMorning.Checked;
                    bool afternoon = cKAfternoon.Checked;
                    bool evening = cKEvening.Checked;

                    ManagementShift managementShift = new(_iShiftAssigning, _iEmployee);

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
                                managementShift.AddToShift(schedule);
                                MessageBox.Show($"Successfully added to shift {employee.Name} on date {day.ToString("dd/MM/yyyy")}");
                            }
                        }
                    }
                    else
                    {
                        dateselected = dTAssignSchedule.Value.ToString("yyyy-MM-dd");
                        Schedule schedule = new Schedule(null, employee, dateselected, morning, afternoon, evening);
                        foreach (var item in managementShift.AssignedEmployees())
                        {
                            if (item.Employee.Id == employee.employeeId && item.Date == dTAssignSchedule.Value.ToString("MM/dd/yyyy"))
                            {
                                stateuniqueshift = false;
                            }
                        }
                        if (stateuniqueshift)
                        {
                            managementShift.AddToShift(schedule);
                            MessageBox.Show($"Successfully added to shift {employee.Name} on date {dTAssignSchedule.Value.ToString("dd/MM/yyyy")}");
                        }
                        else
                        {
                            MessageBox.Show($"This employee is already assigned on this date: {dTAssignSchedule.Value.ToString("dd/MM/yyyy")}!");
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

        private void button1_Click(object sender, EventArgs e)
        {
            UC_AutoSchedule auto = new UC_AutoSchedule();
            this.Hide();
            auto.Show();
        }

        private void btnCreate_Click_1(object sender, EventArgs e)
        {

            if (lBListOfEmployees.SelectedItem != null)
            {
                if (cKMorning.Checked != false || cKAfternoon.Checked != false || cKEvening.Checked != false)
                {
                    Employee employee = (Employee)lBListOfEmployees.SelectedItem;
                    string dateselected = "";
                    bool morning = cKMorning.Checked;
                    bool afternoon = cKAfternoon.Checked;
                    bool evening = cKEvening.Checked;

                    ManagementShift managementShift = new(_iShiftAssigning, _iEmployee);

                    if (cKCalendar.Checked)
                    {
                        SelectionRange selectionRange = monthCalendar.SelectionRange;
                        foreach (DateTime day in EachDay(selectionRange.Start, selectionRange.End))
                        {
                            dateselected = day.ToString("yyyy-MM-dd");
                            Schedule schedule = new Schedule(null, employee, dateselected, morning, afternoon, evening);
                            managementShift.AddToShift(schedule);
                        }
                    }
                    else
                    {
                        dateselected = dTAssignSchedule.Value.ToString("yyyy-MM-dd");
                        Schedule schedule = new Schedule(null, employee, dateselected, morning, afternoon, evening);
                        managementShift.AddToShift(schedule);
                    }

                    MessageBox.Show($"Successfully added to shift {employee.Name}");
                }
                else
                {
                    MessageBox.Show("You did not selected any shifts!");
                }
            }
            else
            {
                MessageBox.Show("You did not selected any employees!");
            }
        }

        private void UC_AssignEmployee_Load(object sender, EventArgs e)
        {

        }
    }
}
