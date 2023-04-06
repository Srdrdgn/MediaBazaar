using DataLayer;
using LogicLayer;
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

        public void OnGet()
        {
        }

        public IActionResult OnPost() 
        {
            managerSickEmployee = new(iSickEmployeeDAL);
            var idUser = User.FindFirst("id").Value;
            Employee employee = new(Convert.ToInt32(idUser), null, null);
            managerSickEmployee.AddSick(employee, DateTime.Now);

            return RedirectToPage("/Profile");
        }
    }
}
