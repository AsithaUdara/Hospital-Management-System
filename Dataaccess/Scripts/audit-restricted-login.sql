-- SC-D04 / TH-D06: Documentation-only SQL script (NOT executed automatically).
-- Purpose: Create a least-privilege SQL Server login/user for the SIMS HMS runtime
-- so the application can SELECT and INSERT into dbo.AuditLogs, while explicitly
-- denying UPDATE and DELETE on dbo.AuditLogs at the database permission layer.
--
-- Note: Run EF Core migrations using a separate elevated/migration account,
-- then configure the application connection string to use this restricted login
-- in staging/production environments.

USE [master];
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'sims_hms_app_login')
BEGIN
    CREATE LOGIN [sims_hms_app_login]
        WITH PASSWORD = N'REPLACE_WITH_STRONG_UNIQUE_PASSWORD',
             CHECK_POLICY = ON,
             CHECK_EXPIRATION = ON;
END
GO

USE [HospitalMS];
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'sims_hms_app_user')
BEGIN
    CREATE USER [sims_hms_app_user] FOR LOGIN [sims_hms_app_login];
END
GO

-- Grant normal application data-access permissions on clinical/identity tables
-- (adjust schema/table permissions as required by your deployment policy).
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[dbo] TO [sims_hms_app_user];
GO

-- Enforce append-only access on dbo.AuditLogs: allow SELECT and INSERT only,
-- and explicitly DENY UPDATE and DELETE (DENY overrides any schema-level GRANT).
GRANT SELECT, INSERT ON OBJECT::[dbo].[AuditLogs] TO [sims_hms_app_user];
DENY UPDATE, DELETE ON OBJECT::[dbo].[AuditLogs] TO [sims_hms_app_user];
GO
