using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentWebApp.Models
{
    public class AppointmentModel
    {
        [Key]
        public int AppointmentId { get; set; }

        [ForeignKey(nameof(Teacher))]
        public int? TeacherId { get; set; }

        [ForeignKey(nameof(Student))]
        public int? StudentId { get; set; }

        [Required]
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly AppointmentTime { get; set; }
        public TimeOnly AppointmentEndTime { get; set; }
        public string Purpose { get; set; }
        public string Status { get; set; } = "Pending"; // "Pending", "Confirmed", "Canceled"

        // Navigation properties
        public TeacherModel? Teacher { get; set; }
        public StudentModel? Student { get; set; }
    }
}
