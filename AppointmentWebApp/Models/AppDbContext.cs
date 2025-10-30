using Microsoft.EntityFrameworkCore;

namespace AppointmentWebApp.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<UserModel> Users { get; set; }
        public DbSet<TeacherModel> Teachers { get; set; }
        public DbSet<StudentModel> Students { get; set; }
        public DbSet<TeacherAvailabilityModel> TeacherAvailabilities { get; set; }
        public DbSet<AppointmentModel> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ❌ Prevent deleting User if Teacher/Student depends on it
            modelBuilder.Entity<TeacherModel>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentModel>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ When teacher is deleted → Appointment.TeacherId = NULL
            modelBuilder.Entity<AppointmentModel>()
                .HasOne(a => a.Teacher)
                .WithMany(t => t.Appointments)
                .HasForeignKey(a => a.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);

            // ✅ When student is deleted → Appointment.StudentId = NULL
            modelBuilder.Entity<AppointmentModel>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.SetNull);

            // ✅ When teacher is deleted → Availability.TeacherId = NULL
            modelBuilder.Entity<TeacherAvailabilityModel>()
                .HasOne(a => a.Teacher)
                .WithMany()
                .HasForeignKey(a => a.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
