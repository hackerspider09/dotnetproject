using AppointmentWebApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AppointmentWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var role = User.FindFirstValue(ClaimTypes.Role);

                return role switch
                {
                    "Admin" => RedirectToAction("Dashboard", "Admin"),
                    "Teacher" => RedirectToAction("Dashboard", "Teacher"),
                    "Student" => RedirectToAction("Dashboard", "Student"),
                    _ => RedirectToAction("Logout")
                };
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
            if (user == null)
            {
                ViewBag.Error = "Invalid login credentials";
                return View();
            }

            // Create authentication claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // Redirect based on Role
            return user.Role switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Teacher" => RedirectToAction("Dashboard", "Teacher"),
                "Student" => RedirectToAction("Dashboard", "Student"),
                _ => RedirectToAction("Login")
            };
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(UserModel model, string firstName, string lastName)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid registration details.";
                return View();
            }

            if (_context.Users.Any(u => u.Email == model.Email))
            {
                ViewBag.Error = "Email already exists.";
                return View();
            }

            var user = new UserModel
            {
                Email = model.Email,
                Password = model.Password,
                Role = model.Role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            // Create related profile based on role
            if (model.Role == "Student")
            {
                var student = new StudentModel
                {
                    UserId = user.UserId,
                    FirstName = firstName,
                    LastName = lastName
                };
                _context.Students.Add(student);
            }
            else if (model.Role == "Teacher")
            {
                var teacher = new TeacherModel
                {
                    UserId = user.UserId,
                    FirstName = firstName,
                    LastName = lastName
                };
                _context.Teachers.Add(teacher);
            }

            _context.SaveChanges();

            // Redirect to login
            TempData["Success"] = "Registration successful! Please log in.";
            return RedirectToAction("Login");
        }

        // Access Denied Page
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
