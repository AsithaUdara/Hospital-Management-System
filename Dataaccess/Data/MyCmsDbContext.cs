using HospitalManagementSystemweb.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Models.Models;

namespace HospitalManagementSystemweb.Dataaccess.Data
{
    // SC-A01: IdentityDbContext adds the AspNet* tables (users, roles, claims, logins, tokens).
    public class MyCmsDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public MyCmsDbContext(DbContextOptions<MyCmsDbContext> options) : base(options)
        {

        }
        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Appointment> appointments { get; set; }
        public DbSet<Department> departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Keep store columns as nvarchar(max) to match the existing Code First migration
            // snapshot. [StringLength]/[MaxLength] on entities still apply for UI validation,
            // but must not shrink DB columns (also needed later for encrypted ciphertext).
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.Property(p => p.Phone).HasColumnType("nvarchar(max)");
                entity.Property(p => p.BloodGroup).HasColumnType("nvarchar(max)");
            });

            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.Property(d => d.Phone).HasColumnType("nvarchar(max)");
            });

            // SC-A01: optional link from a user account to a patient record.
            // Deleting a patient must not delete the login; the link is cleared instead.
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(u => u.Patient)
                      .WithMany()
                      .HasForeignKey(u => u.PatientId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
