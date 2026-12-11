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

            // Same SQL Express DB used by the web app (local Phase 3 setup).
            optionsBuilder.UseSqlServer(
                "Server=.\\SQLEXPRESS;Database=HospitalMS;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True");

            return new MyCmsDbContext(optionsBuilder.Options);
        }
    }
}
