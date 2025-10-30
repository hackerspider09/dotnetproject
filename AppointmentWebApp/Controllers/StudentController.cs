using AppointmentWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AppointmentWebApp.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Dashboard: Student sees all their appointments
        public async Task<IActionResult> Dashboard()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
                return RedirectToAction("Login", "Account");

            var appointments = await _context.Appointments
                .Include(a => a.Teacher)
                .Where(a => a.StudentId == student.StudentId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            ViewBag.Student = student;
            ViewBag.Appointments = appointments;

            return View();
        }

        // ✅ View All Teachers and Book Appointment
        public async Task<IActionResult> BookAppointment()
        {
            var teachers = await _context.Teachers
                .Include(t => t.User)
                .ToListAsync();

            return View(teachers);
        }

        // ✅ View a single teacher’s available slots
        public async Task<IActionResult> ViewAvailability(int teacherId)
        {
            var availabilities = await _context.TeacherAvailabilities
                .Where(a => a.TeacherId == teacherId && !a.isBooked)
                .OrderBy(a => a.DayOfWeek)
                .ToListAsync();

            ViewBag.Teacher = await _context.Teachers.FindAsync(teacherId);
            return View(availabilities);
        }

        // ✅ Book a specific availability
        [HttpPost]
        public async Task<IActionResult> BookSlot(int availabilityId, string purpose)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            var availability = await _context.TeacherAvailabilities.FindAsync(availabilityId);
            if (availability == null || availability.isBooked)
            {
                TempData["Message"] = "Slot unavailable.";
                return RedirectToAction("Dashboard");
            }

            var appointment = new AppointmentModel
            {
                TeacherId = availability.TeacherId,
                StudentId = student.StudentId,
                AppointmentDate = DateOnly.FromDateTime(DateTime.Today.AddDays(availability.DayOfWeek - 1)),
                AppointmentTime = availability.StartTime,
                AppointmentEndTime = availability.EndTime,
                Purpose = purpose,
                Status = "Pending"
            };

            _context.Appointments.Add(appointment);
            availability.isBooked = true;

            await _context.SaveChangesAsync();
            TempData["Message"] = "Appointment booked successfully!";
            return RedirectToAction("Dashboard");
        }

        // ✅ Cancel an existing appointment
        [HttpPost]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            appointment.Status = "Canceled";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Appointment canceled.";
            return RedirectToAction("Dashboard");
        }

        // ✅ Logout shortcut
        public IActionResult Logout()
        {
            return RedirectToAction("Logout", "Account");
        }


    }
}
