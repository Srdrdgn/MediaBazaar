using DataLayer;
using LogicLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using LogicLayer.Management;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;

namespace MediaBazaarWeb.Pages
{
    public class LoginModel : PageModel
    {
        IEmployeeDAL _iEmployee = new DALEmployeeAdministration();
        EmployeeManager employeeManager;

        [BindProperty]
        [EmailAddress]
        public string Email { get; set; }
        [BindProperty]
        [Required]
        public string Password { get; set; }

        public void OnGet()
        {
            ViewData["User"] = HttpContext.Session.GetString("email");
        }

        public IActionResult OnPost()
        {
            employeeManager = new EmployeeManager(_iEmployee);


            if (!ModelState.IsValid)
            {
                return Page();
            }
            else
            {
                Employee employee = employeeManager.GetEmployeeByEmail(Email);
                if (employee.employeePassword == null)
                {
                    ModelState.AddModelError("Email", "User with that email doesn't exist");
                    return Page();
                }

                bool isValid = PasswordTools.VerifyPassword(Password, employee.employeePassword, Convert.FromHexString(employee.employeePasswordSalt));
                if (isValid)
                {
                    List<Claim> claims = new List<Claim>();
                    claims.Add(new Claim(ClaimTypes.Name, Email));
                    claims.Add(new Claim("id", employee.employeeId.ToString()));

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));
                }
                else
                {
                    ModelState.AddModelError("Password", "The password you supplied is invalid");
                    return Page();
                }

                if ((Request.Headers["Referer"].ToString().Contains("?ReturnUrl")))
                {
                    return Page();
                }
                else
                {
                    return Redirect("/Index");
                }
            }
        }
    }
}
