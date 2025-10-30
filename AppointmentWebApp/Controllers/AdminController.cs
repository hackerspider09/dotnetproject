using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppointmentWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentWebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // ===============================
        // DASHBOARD
        // ===============================
        public async Task<IActionResult> Dashboard()
        {
            var teachers = await _context.Teachers.ToListAsync();
            var students = await _context.Students.ToListAsync();
            var appointments = await _context.Appointments
                .Include(a => a.Student)
                .Include(a => a.Teacher)
                .ToListAsync();

            ViewBag.TeacherCount = teachers.Count;
            ViewBag.StudentCount = students.Count;
            ViewBag.AppointmentCount = appointments.Count;

            return View(appointments);
        }

        // ===============================
        // MANAGE TEACHERS
        // ===============================
        public async Task<IActionResult> ManageTeachers()
        {
            var teachers = await _context.Teachers.ToListAsync();
            return View(teachers);
        }

        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageTeachers));
        }

        // ===============================
        // MANAGE STUDENTS
        // ===============================
        public async Task<IActionResult> ManageStudents()
        {
            var students = await _context.Students.ToListAsync();
            return View(students);
        }

        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageStudents));
        }

        // ===============================
        // MANAGE APPOINTMENTS
        // ===============================
        public async Task<IActionResult> ManageAppointments()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Teacher)
                .Include(a => a.Student)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageAppointments));
        }
    }
}
