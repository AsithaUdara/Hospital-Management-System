using System.Data.Common;

namespace HospitalManagementSystemweb.Security
{
    /// <summary>
    /// SC-C03 / POL-CRYP-05: require Encrypted SQL connections.
    /// Production must not bypass certificate validation.
    /// </summary>
    public static class SqlConnectionSecurity
    {
        /// <returns>Optional Development warning when TrustServerCertificate=True.</returns>
        public static string? EnsureCompliant(string? connectionString, IHostEnvironment env)
        {
            if (string.IsNullOrWhiteSpace(connectionString)
                || connectionString.Contains("REPLACE_VIA_USER_SECRETS", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "ConnectionStrings:DefaultConnection is not configured. See docs/MemberC-LocalSecrets.md.");
            }

            var builder = new DbConnectionStringBuilder { ConnectionString = connectionString };

            if (!IsEncryptEnabled(builder))
            {
                throw new InvalidOperationException(
                    "SC-C03: Connection string must include Encrypt=True. See docs/SC-C03-SQL-TLS.md.");
            }

            var trustsAnyCert = IsTrustServerCertificateEnabled(builder);
            if (env.IsProduction() && trustsAnyCert)
            {
                throw new InvalidOperationException(
                    "SC-C03: Production must use TrustServerCertificate=False with a CA-signed SQL certificate. See docs/SC-C03-SQL-TLS.md.");
            }

            if (!env.IsProduction() && trustsAnyCert)
            {
                return "SC-C03: TrustServerCertificate=True is allowed only for local SQL Express. Use TrustServerCertificate=False with a CA-signed cert in staging/production (VT-C02).";
            }

            return null;
        }

        private static bool IsEncryptEnabled(DbConnectionStringBuilder builder)
        {
            if (!TryGet(builder, out var value, "Encrypt", "encrypt"))
            {
                // Microsoft.Data.SqlClient defaults Encrypt=True on modern versions,
                // but we still require an explicit flag for viva / VT-C02 clarity.
                return false;
            }

            return IsTruthy(value);
        }

        private static bool IsTrustServerCertificateEnabled(DbConnectionStringBuilder builder)
        {
            if (!TryGet(builder, out var value, "TrustServerCertificate", "trust server certificate"))
            {
                return false;
            }

            return IsTruthy(value);
        }

        private static bool TryGet(DbConnectionStringBuilder builder, out string value, params string[] keys)
        {
            foreach (var key in keys)
            {
                if (builder.ContainsKey(key) && builder[key] is not null)
                {
                    value = builder[key]?.ToString() ?? string.Empty;
                    return true;
                }
            }

            value = string.Empty;
            return false;
        }

        private static bool IsTruthy(string value) =>
            value.Equals("true", StringComparison.OrdinalIgnoreCase)
            || value.Equals("yes", StringComparison.OrdinalIgnoreCase)
            || value.Equals("1", StringComparison.OrdinalIgnoreCase)
            || value.Equals("mandatory", StringComparison.OrdinalIgnoreCase);
    }
}
