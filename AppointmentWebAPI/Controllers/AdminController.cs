using AppointmentWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // ===============================
        // DASHBOARD
        // ===============================
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var teacherCount = await _context.Teachers.CountAsync();
            var studentCount = await _context.Students.CountAsync();
            var appointmentCount = await _context.Appointments.CountAsync();

            var stats = new
            {
                TeacherCount = teacherCount,
                StudentCount = studentCount,
                AppointmentCount = appointmentCount
            };

            return Ok(stats);
        }

        [HttpGet("appointments")]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Student)
                .Include(a => a.Teacher)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return Ok(appointments);
        }

        // ===============================
        // MANAGE TEACHERS
        // ===============================
        [HttpGet("teachers")]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _context.Teachers
                .Include(t => t.User)
                .ToListAsync();
            return Ok(teachers);
        }

        [HttpDelete("teacher/{id}")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ===============================
        // MANAGE STUDENTS
        // ===============================
        [HttpGet("students")]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _context.Students
                .Include(s => s.User)
                .ToListAsync();
            return Ok(students);
        }

        [HttpDelete("student/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ===============================
        // MANAGE APPOINTMENTS
        // ===============================
        [HttpDelete("appointment/{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
                return NotFound();

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
