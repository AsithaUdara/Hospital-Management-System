using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HospitalManagementSystemweb.Dataaccess.Data
{
    /// <summary>
    /// Lets EF tools create MyCmsDbContext at design time from the Dataaccess project
    /// (e.g. "dotnet ef database update" with no --startup-project).
    /// Runtime still uses Program.cs + appsettings / user-secrets.
    /// </summary>
    public sealed class MyCmsDbContextFactory : IDesignTimeDbContextFactory<MyCmsDbContext>
    {
        public MyCmsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MyCmsDbContext>();

            // Design-time ONLY (dotnet ef). Runtime uses user-secrets / env (SC-C04).
            // Windows Auth — no password in this string; still do not treat as a production secret.
            optionsBuilder.UseSqlServer(
                "Server=.\\SQLEXPRESS;Database=HospitalMS;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True");

            return new MyCmsDbContext(optionsBuilder.Options);
        }
    }
}
