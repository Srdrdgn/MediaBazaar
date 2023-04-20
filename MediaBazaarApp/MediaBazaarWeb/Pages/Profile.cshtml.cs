using DataLayer;
using LogicLayer;
using LogicLayer.Interface;
using LogicLayer.Management;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace MediaBazaarWeb.Pages
{
    [Authorize]
    public class ProfileModel : PageModel
    {
        IEmployeeDAL _iEmployee = new DALEmployeeAdministration();
        EmployeeManager employeeManager;

        public Employee employee { get; set; }

        [BindProperty, Required]
        public string Phone { get; set; }
        [BindProperty, Required]
        public string EmergencyContact { get; set; }
        [BindProperty, Required]
        public string Address { get; set; }
        [BindProperty, Required]
        public string Zipcode { get; set; }
        [BindProperty, Required]
        public string City { get; set; }
        [BindProperty, Required]
        public string State { get; set; }
        [BindProperty, Required]
        public string Country { get; set; }


        public ProfileModel()
        {
            employeeManager = new EmployeeManager(_iEmployee);
        }

        public void OnGet()
        {
            GetEmployeeDetails();
        }

        public IActionResult OnPostEditDetails()
        {
            GetEmployeeDetails();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            int userId = Convert.ToInt32((User.Identity as ClaimsIdentity).FindFirst("id").Value);
            bool success = employeeManager.UpdateEmployeeDetails(userId, Phone, EmergencyContact, Address.Trim(), Zipcode.Trim(), City.Trim(), State.Trim(), Country.Trim());

            if (success)
            {
                TempData["Message"] = "You have sucessfully changed your details";
                return RedirectToPage("Profile");
            }
            return Page();
        }

        private void GetEmployeeDetails()
        {
            string email = User.Identity.Name;
            employee = employeeManager.GetEmployeeByEmail(email);
        }
    }
}
