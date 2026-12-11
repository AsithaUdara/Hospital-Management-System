using Dataaccess.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HospitalManagementSystemweb.Dataaccess.Data
{
    /// <summary>
    /// Design-time factory for EF tools. Runtime uses Program.cs + user-secrets.
    /// </summary>
    public sealed class MyCmsDbContextFactory : IDesignTimeDbContextFactory<MyCmsDbContext>
    {
        public MyCmsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MyCmsDbContext>();

            // Design-time ONLY (dotnet ef). Runtime uses user-secrets / env (SC-C04).
            optionsBuilder.UseSqlServer(
                "Server=.\\SQLEXPRESS;Database=HospitalMS;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True");

            // Dummy 32-byte key for migrations / design-time only — never used at runtime.
            var designTimeKey = Convert.ToBase64String(new byte[32]);
            var encryption = new AesEncryptionProvider(designTimeKey);

            return new MyCmsDbContext(optionsBuilder.Options, encryption);
        }
    }
}
