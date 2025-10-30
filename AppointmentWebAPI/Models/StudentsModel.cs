using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppointmentWebAPI.Models
{
    public class StudentModel
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [ForeignKey(nameof(User) )]
        public int? UserId { get; set; }
        public UserModel? User { get; set; }


        public ICollection<AppointmentModel>? Appointments { get; set; }
    }
}
