using DataLayer;
using LogicLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using LogicLayer.Management;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace MediaBazaarWeb.Pages
{
    [Authorize]
    public class SickPageModel : PageModel
    {
        ISickEmployeeDAL iSickEmployeeDAL = new SickEmployeeDAL();
        ManagerSickEmployee managerSickEmployee;

        IShiftAssigning iShiftAssigning = new DALShiftAssigning();
        ManagementShift managerShift;

        IEmployeeDAL iEmployee = new DALEmployeeAdministration();

        IAbsent iAbsent = new AbsentDAL();
        ManagementAbsent managementAbsent;

        public List<Schedule> AssignedEmployees { get; set; }
        public int checkforshifttoday = 0;

        [BindProperty]
        public DateTime StartDate { get; set; }

        [BindProperty]
        public DateTime EndDate { get; set; }

        [BindProperty]
        public string Reason { get; set; }
        [BindProperty]
        public string status { get; set; }

        public void OnGet()
        {
            managerShift = new ManagementShift(iShiftAssigning, iEmployee);
            AssignedEmployees = managerShift.AssignedEmployees();

            StartDate = DateTime.Now.Date;
            EndDate = DateTime.Now.Date;
        }

        public IActionResult OnPost(int scheduleValue) 
        {
            managerShift = new ManagementShift(iShiftAssigning, iEmployee);
            managerSickEmployee = new(iSickEmployeeDAL);
            var idUser = User.FindFirst("id").Value;
            Employee employee = new(Convert.ToInt32(idUser), null, null);
            managerSickEmployee.AddSick(employee, DateTime.Now);

            Schedule schedule = new(scheduleValue, null, null, false, false, false);
            managerShift.DeleteShift(schedule);

            return RedirectToPage("/SickPage");
        }

        public IActionResult OnPostAbsence(int scheduleValue)
        {
            managementAbsent = new(iAbsent);
            EmployeeManager employeeManager = new(iEmployee);



            int id = Convert.ToInt32(User.FindFirst("id").Value);
            Employee employee = employeeManager.GetEmployee(id);
            DateOnly startDate = DateOnly.FromDateTime(StartDate);
            string startdate = startDate.ToString("yyyy-MM-dd");

            DateOnly endDate = DateOnly.FromDateTime(EndDate);
            string enddate = endDate.ToString("yyyy-MM-dd");

            Absent absent = new(0, Convert.ToDateTime(startdate), Convert.ToDateTime(enddate), Reason, status, employee);
            bool success = managementAbsent.AddAbsent(absent);

            if (success)
            {
                TempData["Message"] = "You have submitted your absence";//TODO: check why it doesn't show the message
                return RedirectToPage("/SickPage");
            }
            return Page();
        }
    }
}
