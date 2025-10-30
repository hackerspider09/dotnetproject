using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentWebApp.Models
{
    public class TeacherAvailabilityModel
    {
        [Key]
        public int AvailabilityId { get; set; }
        [Required]
        public int DayOfWeek { get; set; } // 1=Monday....
        [Required]
        public TimeOnly StartTime { get; set; }
        [Required]
        public TimeOnly EndTime { get; set; }

        public bool isBooked { get; set; } = false;

        [ForeignKey(nameof(Teacher))]
        public int? TeacherId { get; set; }
        public TeacherModel? Teacher { get; set; }
    }
}
