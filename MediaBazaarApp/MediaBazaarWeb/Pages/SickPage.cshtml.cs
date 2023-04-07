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

        public List<Schedule> AssignedEmployees { get; set; }
        public int checkforshifttoday = 0;

        public void OnGet()
        {
            managerShift = new ManagementShift(iShiftAssigning);
            AssignedEmployees = managerShift.AssignedEmployees();
        }

        public IActionResult OnPost(int scheduleValue) 
        {
            managerShift = new ManagementShift(iShiftAssigning);
            managerSickEmployee = new(iSickEmployeeDAL);
            var idUser = User.FindFirst("id").Value;
            Employee employee = new(Convert.ToInt32(idUser), null, null);
            managerSickEmployee.AddSick(employee, DateTime.Now);

            Schedule schedule = new(scheduleValue, null, null, false, false, false);
            managerShift.DeleteShift(schedule);

            return RedirectToPage("/Profile");
        }
    }
}
