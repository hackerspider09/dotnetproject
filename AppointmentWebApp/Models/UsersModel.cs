using System.ComponentModel.DataAnnotations;

namespace AppointmentWebApp.Models
{
    public class UserModel
    {
        [Key]
        public int UserId { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // "Admin", "Teacher", "Student"
    }
}
