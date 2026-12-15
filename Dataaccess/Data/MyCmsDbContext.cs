using Dataaccess.Security;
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
        private readonly IAesEncryptionProvider _encryption;

        public MyCmsDbContext(
            DbContextOptions<MyCmsDbContext> options,
            IAesEncryptionProvider encryption) : base(options)
        {
            _encryption = encryption;
        }

        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Appointment> appointments { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<AuditLog> auditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Keep store columns as nvarchar(max) (ciphertext is larger than plaintext).
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.Property(p => p.Phone).HasColumnType("nvarchar(max)");
                entity.Property(p => p.BloodGroup).HasColumnType("nvarchar(max)");
            });

            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.Property(d => d.Phone).HasColumnType("nvarchar(max)");
            });

            // SC-C01 / POL-CRYP-03: AES-256-GCM on sensitive Patient fields (TH-C01, TH-C05).
            var encrypted = new EncryptedStringConverter(_encryption);
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.Property(p => p.Phone).HasConversion(encrypted);
                entity.Property(p => p.Address).HasConversion(encrypted);
                entity.Property(p => p.BloodGroup).HasConversion(encrypted);
                entity.Property(p => p.EmergencyContact).HasConversion(encrypted);
            });

            // SC-A01: optional link from a user account to a patient record.
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(u => u.Patient)
                      .WithMany()
                      .HasForeignKey(u => u.PatientId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // SC-D01..D05: AuditLogs table configuration.
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AuditLogs");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.UserId).IsRequired().HasMaxLength(450);
                entity.Property(a => a.UserName).IsRequired().HasMaxLength(256);
                entity.Property(a => a.Action).IsRequired().HasMaxLength(32);
                entity.Property(a => a.EntityType).IsRequired().HasMaxLength(128);
                entity.Property(a => a.EntityId).IsRequired().HasMaxLength(128);
                entity.Property(a => a.OldValues).HasColumnType("nvarchar(max)");
                entity.Property(a => a.NewValues).HasColumnType("nvarchar(max)");
                entity.Property(a => a.IpAddress).HasMaxLength(64);
                entity.Property(a => a.TimestampUtc).IsRequired();
                entity.HasIndex(a => new { a.EntityType, a.EntityId });
                entity.HasIndex(a => a.TimestampUtc);
            });
        }
    }
}
