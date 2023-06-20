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
        IEmployeeDAL EmployeeDAL = new DALEmployeeAdministration();
        ManagementShift managerShift;
        EmailHandler emailSender;
        IEmailHandler emailHandler;
        IEmployeeDAL _iEmployee = new DALEmployeeAdministration();
        EmployeeManager employeeManager;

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
        
        public DateTime todaysDate = DateTime.Now;
        public SickPageModel()
        {
            employeeManager = new EmployeeManager(_iEmployee);
            emailSender = new EmailHandler(emailHandler);
        }

        public void OnGet()
        {
            managerShift = new ManagementShift(iShiftAssigning, _iEmployee);
            AssignedEmployees = managerShift.AssignedEmployees();
            
            StartDate = DateTime.Now.Date;
            EndDate = DateTime.Now.Date;
        }

        public IActionResult OnPost(int scheduleValue, Employee[] employees) 
        {
            managerShift = new ManagementShift(iShiftAssigning, _iEmployee);
            managerSickEmployee = new(iSickEmployeeDAL);
            int userID = Convert.ToInt32(User.FindFirst("id").Value);
            Employee employee = employeeManager.GetEmployee(userID);
            managerSickEmployee.AddSick(employee, DateTime.Now);

            Schedule schedule = new(scheduleValue, null, null, false, false, false);
            
            employees = employeeManager.GetAllHRManagers();

            emailSender.SendMailtoHR(employees, "Rescheduling Needed",
                $"Dear HR Manager,\n\n" +
                $"The employee {employee.Name} (ID: {employee.employeeId}) from the {employee.EmpDepartment.ToLower()} department called in sick.\n" +
                $"Please schedule somebody to cover his/her shift\n\n" +
                $"Thank you,\nMedia Bazaar");
            managerShift.DeleteShift(schedule);
            return RedirectToPage("/SickPage");
        }

        public IActionResult OnPostAbsence(int scheduleValue)
        {
            managementAbsent = new(iAbsent);
            EmployeeManager employeeManager = new(_iEmployee);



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
                TempData["Message"] = "You have submitted your absence";
                return RedirectToPage("/SickPage");
            }
            return Page();
        }
    }
}
