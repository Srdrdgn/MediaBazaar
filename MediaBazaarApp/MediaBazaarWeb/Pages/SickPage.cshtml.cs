using DataLayer;
using LogicLayer.Interface;
using LogicLayer.Management;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MediaBazaarWeb.Pages
{
    public class SickPageModel : PageModel
    {
        ISickEmployeeDAL iSickEmployeeDAL = new SickEmployeeDAL();
        ManagerSickEmployee managerSickEmployee;

        public void OnGet()
        {
        }

        public void OnPost() 
        {
            managerSickEmployee.AddSick();
        }
    }
}
