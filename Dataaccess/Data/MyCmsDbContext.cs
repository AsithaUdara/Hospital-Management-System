using HospitalManagementSystemweb.Models;
using Microsoft.EntityFrameworkCore;
using Models.Models;

namespace HospitalManagementSystemweb.Dataaccess.Data
{
    public class MyCmsDbContext : DbContext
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
        }
    }
}
