using AppointmentWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace AppointmentWebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class APIAdminController : Controller
    {
        private readonly HttpClient _httpClient;

        public APIAdminController(IHttpClientFactory factory)
        {
            // 👇 matches the client name you configured in Program.cs
            _httpClient = factory.CreateClient("api");
        }

        // ===============================
        // DASHBOARD (Calls WebAPI)
        // ===============================
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                // Call API for stats
                var stats = await _httpClient.GetFromJsonAsync<Dictionary<string, int>>("api/admin/dashboard");

                ViewBag.TeacherCount = stats?["teacherCount"] ?? 0;
                ViewBag.StudentCount = stats?["studentCount"] ?? 0;
                ViewBag.AppointmentCount = stats?["appointmentCount"] ?? 0;

                // Call API for appointments list
                var appointments = await _httpClient.GetFromJsonAsync<List<AppointmentModel>>("api/admin/appointments");

                return View(appointments);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Failed to load dashboard data. " + ex.Message;
                return View(new List<AppointmentModel>());
            }
        }

        // ===============================
        // MANAGE TEACHERS
        // ===============================
        public async Task<IActionResult> ManageTeachers()
        {
            try
            {
                var teachers = await _httpClient.GetFromJsonAsync<List<TeacherModel>>("api/admin/teachers");
                return View(teachers ?? new List<TeacherModel>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error fetching teachers: " + ex.Message;
                return View(new List<TeacherModel>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            await _httpClient.DeleteAsync($"api/admin/teacher/{id}");
            return RedirectToAction(nameof(ManageTeachers));
        }

        // ===============================
        // MANAGE STUDENTS
        // ===============================
        public async Task<IActionResult> ManageStudents()
        {
            try
            {
                var students = await _httpClient.GetFromJsonAsync<List<StudentModel>>("api/admin/students");
                return View(students ?? new List<StudentModel>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error fetching students: " + ex.Message;
                return View(new List<StudentModel>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _httpClient.DeleteAsync($"api/admin/student/{id}");
            return RedirectToAction(nameof(ManageStudents));
        }

        // ===============================
        // MANAGE APPOINTMENTS
        // ===============================
        public async Task<IActionResult> ManageAppointments()
        {
            try
            {
                var appointments = await _httpClient.GetFromJsonAsync<List<AppointmentModel>>("api/admin/appointments");
                return View(appointments ?? new List<AppointmentModel>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error fetching appointments: " + ex.Message;
                return View(new List<AppointmentModel>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            await _httpClient.DeleteAsync($"api/admin/appointment/{id}");
            return RedirectToAction(nameof(ManageAppointments));
        }
    }
}
