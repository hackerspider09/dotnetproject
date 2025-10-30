using AppointmentWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AppointmentWebApp.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly AppDbContext _context;

        public TeacherController(AppDbContext context)
        {
            _context = context;
        }

        // =======================
        // 🏠 Dashboard
        // =======================
        public async Task<IActionResult> Dashboard()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return RedirectToAction("Login", "Account");

            var appointments = await _context.Appointments
                .Include(a => a.Student)
                .Where(a => a.TeacherId == teacher.TeacherId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            ViewBag.Teacher = teacher;
            ViewBag.Appointments = appointments;

            return View();
        }


        // =======================
        // 📄 Appointment Details
        // =======================
        public async Task<IActionResult> Details(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Student)
                .Include(a => a.Teacher)
                .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if (appointment == null)
                return NotFound();

            return View(appointment);
        }

        // =======================
        // 📅 View Availability List
        // =======================
        public async Task<IActionResult> AvailabilityList()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return RedirectToAction("Login", "Account");

            var availabilities = await _context.TeacherAvailabilities
                .Where(a => a.TeacherId == teacher.TeacherId)
                .OrderBy(a => a.DayOfWeek)
                .ToListAsync();

            return View(availabilities);
        }

        // =======================
        // ➕ Add New Availability
        // =======================
        [HttpGet]
        public IActionResult CreateAvailability()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAvailability(TeacherAvailabilityModel model)
        {


            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return Unauthorized();

            model.TeacherId = teacher.TeacherId;
            _context.TeacherAvailabilities.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("AvailabilityList");
        }

        // =======================
        // ✏️ Edit Availability
        // =======================
        [HttpGet]
        public async Task<IActionResult> EditAvailability(int id)
        {
            var availability = await _context.TeacherAvailabilities.FindAsync(id);
            if (availability == null)
                return NotFound();

            return View(availability);
        }

        [HttpPost]
        public async Task<IActionResult> EditAvailability(TeacherAvailabilityModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("AvailabilityList");
        }

        // =======================
        // ❌ Delete Availability
        // =======================
        [HttpGet]
        public async Task<IActionResult> DeleteAvailability(int id)
        {
            var availability = await _context.TeacherAvailabilities.FindAsync(id);
            if (availability == null)
                return NotFound();

            return View(availability);
        }

        [HttpPost, ActionName("DeleteAvailability")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var availability = await _context.TeacherAvailabilities.FindAsync(id);
            if (availability == null)
                return NotFound();

            _context.TeacherAvailabilities.Remove(availability);
            await _context.SaveChangesAsync();

            return RedirectToAction("AvailabilityList");
        }


        // ✅ Update appointment status (Approve / Reject)
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            appointment.Status = status;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Appointment {status} successfully.";
            return RedirectToAction("Dashboard");
        }

        // ✅ Redirect to availability list page
        public IActionResult ManageAvailability()
        {
            return RedirectToAction("AvailabilityList");
        }

        // ✅ Redirect to create availability page
        public IActionResult AddAvailability()
        {
            return RedirectToAction("CreateAvailability");
        }

        // ✅ Logout shortcut
        public IActionResult Logout()
        {
            return RedirectToAction("Logout", "Account");
        }
    }
}
