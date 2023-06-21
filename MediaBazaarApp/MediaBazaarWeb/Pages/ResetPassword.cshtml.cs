using LogicLayer.Container;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataLayer;
using LogicLayer.Interface;
using LogicLayer.Management;
using LogicLayer;

namespace MediaBazaarWeb.Pages
{
    public class ResetPasswordModel : PageModel
    {
        IEmployeeDAL _iEmployee = new DALEmployeeAdministration(); 

        public new Employee Employee { get; set; }
        [BindProperty]
        public string newPassword { get; set; }
        [BindProperty]
        public string confirmPassword { get; set; }
        public DALEmployeeAdministration EmployeeRepository { get; set; }
        public EmployeeManager EmployeeManager { get; set; }
        public int? EmployeeID { get; set; }

        public ResetPasswordModel()
        {
            EmployeeManager = new EmployeeManager(_iEmployee);
            EmployeeRepository = new();
        }

        public void OnGet()
        {
            if (HttpContext.Session.Get("EmployeeID") != null)
            {
                EmployeeID = HttpContext.Session.GetInt32("EmployeeID");
                foreach (Employee employee in EmployeeManager.GetAllEmployees())
                {
                    if (employee.Id == EmployeeID)
                    {
                        Employee = employee;
                    }
                }
            }
        }

        public IActionResult OnPost()
        {
            EmployeeID = Convert.ToInt32(User.FindFirst("id").Value);

            if (EmployeeID.HasValue)
            {
                Employee foundEmployee = EmployeeManager.GetEmployee(EmployeeID.Value);

                if (foundEmployee != null)
                {
                    ////if (foundEmployee.employeePassword == newPassword)
                    ////{
                    ////    ModelState.AddModelError("PasswordIdentical", "The new password is identical to the old one");
                    ////}

                    if (newPassword != confirmPassword)
                    {
                        ModelState.AddModelError("PasswordNotMatch", "The confirmation and new password are not the same");
                    }

                    if (!PasswordTools.ValidatePassword(newPassword))
                    {
                        ModelState.AddModelError("PasswordInvalid", "Please choose a password that is between 8 and 20 characters long, includes at least one uppercase letter, one lowercase letter, one digit, and one special character.");
                    }

                    if (ModelState.IsValid)
                    {
                        byte[] salt;
                        string hashedPassword = PasswordTools.HashPasword(newPassword, out salt);

                        foundEmployee.employeePassword = hashedPassword;
                        foundEmployee.employeePasswordSalt = Convert.ToHexString(salt);

                        EmployeeManager.UpdatePassword(foundEmployee.employeeEmail, foundEmployee.employeePassword, foundEmployee.employeePasswordSalt);
                        return RedirectToPage("/Index");
                    }
                }
            }
            return Page();
        }
    }
}
