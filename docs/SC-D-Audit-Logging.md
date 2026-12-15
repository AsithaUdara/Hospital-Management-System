# Category D — Audit Logging, State Transition Tracking & Non-Repudiation (`SC-D01` to `SC-D05`)

**Owner:** Member D (Mayadunna M.W.S., 225117C)  
**Branch:** `feature/sec-audit-logging`  
**Mitigated Threats:** `TH-D01`, `TH-D02`, `TH-D03`, `TH-D04`, `TH-D05`, `TH-D06` (`R-AUDT-01`)

---

## 1. Design Summary

- **`SC-D01` (Centralized Interceptor):** `Dataaccess/Audit/AuditSaveChangesInterceptor.cs` extends EF Core `SaveChangesInterceptor` (both `SavingChanges` and `SavingChangesAsync`, plus `SavedChanges`/`SavedChangesAsync` and `SaveChangesFailed`/`SaveChangesFailedAsync`). Registered as scoped in `HospitalManagementSystemweb/Program.cs` and attached to `MyCmsDbContext` via `AddInterceptors(...)`, so all controller/repository/UnitOfWork saves on `Appointment` are audited centrally without modifying `AppointmentController`, `UnitofworkClass`, or `AppointmentRepoClass`.
- **`SC-D02` (Old/New Values & Data Minimisation):**
  - Strictly audits a whitelisted set of `Appointment` scalar properties: `Status`, `Date`, `Time`, `Number`, `DoctorId`, `PatientId`.
  - Navigation properties (`Patient`, `Doctor`) and all Patient PII (`Phone`, `Address`, `BloodGroup`, `EmergencyContact`, `Name`) are never serialized.
  - On `Update`, `OriginalValues` and `CurrentValues` are compared per whitelisted property so blanket `_db.Update(...)` calls do not log unchanged fields; if no whitelisted field changed, no audit row is written.
  - On `Delete`, `OldValues` records the whitelisted `OriginalValues` and `NewValues` is `null`.
  - On `Create`, `OldValues` is `null` and `NewValues` records the whitelisted `CurrentValues` alongside the database-generated `EntityId`.
  - `AuditLog` has no foreign keys or navigation properties so audit history survives deletion of the appointment or user account.
- **`SC-D03` (Actor Attribution & UTC Time):**
  - Reads `UserId` (`ClaimTypes.NameIdentifier`) and `UserName` (`User.Identity.Name`) via `IHttpContextAccessor`.
  - Unauthenticated/background operations (no `HttpContext` or unauthenticated principal) use `system-service` for both `UserId` and `UserName` (never empty or `"anonymous"`).
  - Captures `HttpContext.Connection.RemoteIpAddress`, normalizing IPv4-mapped IPv6 addresses via `MapToIPv4()`. `X-Forwarded-For` is intentionally ignored to prevent client spoofing.
  - Records `TimestampUtc = DateTime.UtcNow`.
- **`SC-D05` (Same-Transaction Atomicity):**
  - `Update` and `Delete` audit rows are added to the same `MyCmsDbContext` before `SaveChanges` executes, committing or rolling back atomically with the appointment change.
  - `Create` (`Added`) appointments require the database-generated `Id`. When no ambient transaction is active, `SavingChanges`/`SavingChangesAsync` opens an explicit `IDbContextTransaction`. `SavedChanges`/`SavedChangesAsync` reads the real `Id`, inserts the `AuditLog` row using a recursion guard (`IsSavingAudit`), and commits. If either step fails, `SaveChangesFailed`/`SavedChangesFailedAsync` or the `catch` block rolls back and rethrows, disposing the transaction and resetting the guard in `finally`.
- **`SC-D04` (Append-Only Enforcement):**
  - **Application layer:** `AuditSaveChangesInterceptor` throws `InvalidOperationException("Audit records are append-only.")` if any `AuditLog` entry is tracked in `Modified` or `Deleted` state.
  - **Database layer:** Migration `20261215061354_SC_D01_AddAuditLog` creates `dbo.AuditLogs` (with indexes on `(EntityType, EntityId)` and `TimestampUtc`) and attaches an `INSTEAD OF UPDATE, DELETE` trigger (`dbo.TR_AuditLogs_AppendOnly`) that raises `THROW 51000, 'Audit records are append-only.', 1;`.
  - **Least-privilege DB script:** `Dataaccess/Scripts/audit-restricted-login.sql` provides a reference script (not executed automatically) granting `SELECT, INSERT` and explicitly `DENY UPDATE, DELETE` on `dbo.AuditLogs` for a dedicated runtime SQL login.

---

## 2. Changed & Added Files

| File | Purpose |
| --- | --- |
| `Models/Models/AuditLog.cs` | New `AuditLog` entity (no FKs or navigation properties) |
| `Dataaccess/Dataaccess.csproj` | Added `<FrameworkReference Include="Microsoft.AspNetCore.App" />` for `IHttpContextAccessor` |
| `Dataaccess/Data/MyCmsDbContext.cs` | Added `DbSet<AuditLog> auditLogs` and `AuditLogs` table/index configuration |
| `Dataaccess/Audit/AuditSaveChangesInterceptor.cs` | Central `SaveChangesInterceptor` (`SC-D01`–`SC-D05`) |
| `HospitalManagementSystemweb/Program.cs` | Registered `AddHttpContextAccessor()`, `AuditSaveChangesInterceptor`, and `AddInterceptors(...)` |
| `Dataaccess/Migrations/20261215061354_SC_D01_AddAuditLog.cs` | Migration creating `dbo.AuditLogs`, indexes, and `dbo.TR_AuditLogs_AppendOnly` trigger |
| `Dataaccess/Migrations/20261215061354_SC_D01_AddAuditLog.Designer.cs` | EF Core migration designer metadata |
| `Dataaccess/Migrations/MyCmsDbContextModelSnapshot.cs` | Updated EF Core model snapshot |
| `Dataaccess/Scripts/audit-restricted-login.sql` | Documentation-only SQL script for least-privilege runtime DB user |
| `docs/SC-D-Audit-Logging.md` | Design summary, residual risks, and `VT-D01`–`VT-D07` verification plan |

---

## 3. Residual Risks

1. **Privileged Database Accounts (`db_owner` / `sysadmin`):** A DBA or login with `ALTER` / `CONTROL` / `db_owner` permissions can drop or disable `dbo.TR_AuditLogs_AppendOnly` or alter `dbo.AuditLogs` directly. Mitigate operationally by running the application under a restricted login (see `Dataaccess/Scripts/audit-restricted-login.sql`) and shipping audit records off-box.
2. **No Centralized SIEM / Off-Host Log Forwarding:** Audit rows are stored only in `HospitalMS.dbo.AuditLogs` and are not yet forwarded to an external immutable log sink or alerted on anomalies.
3. **Client IP Behind Reverse Proxy / Load Balancer:** The interceptor reads `HttpContext.Connection.RemoteIpAddress` and does not inspect `X-Forwarded-For`. If deployed behind a reverse proxy without validated `ForwardedHeaders` middleware, `IpAddress` will record the proxy IP instead of the client IP.
4. **Raw SQL / Bulk Operations Bypass:** EF Core `ExecuteUpdate`, `ExecuteDelete`, or raw SQL commands bypass `SaveChangesInterceptor`. Currently none are used on `Appointment`, but future code must avoid them or log explicitly.
5. **Entity Scope:** By design (`SC-D01`–`SC-D05`), only `Appointment` state transitions (`Create`, `Update`, `Delete`) are audited. Changes to `Patient`, `Doctor`, `Department`, or Identity tables are not covered by this interceptor.

---

## 4. Verification Plan (`VT-D01` to `VT-D07`)

> Run all tests locally against `.\SQLEXPRESS` (`HospitalMS`) using test accounts only. Apply the migration first:
> ```powershell
> dotnet ef database update --project Dataaccess --startup-project HospitalManagementSystemweb
> ```

| Test ID | Threat / Policy | Exact Steps & SQL Query | Expected Result | Actual Result | HTTP Status | Pass/Fail | Screenshot |
| --- | --- | --- | --- | --- | --- | --- | --- |
| **VT-D01** | `TH-D01` | 1. Log in as Admin test account (complete forced password change and 2FA setup).<br>2. Edit an appointment whose `Status` is `Pending`, change `Status` to `Cancelled`, and save.<br>3. Run SQL:<br>`SELECT TOP 5 Id, Action, EntityType, EntityId, TimestampUtc FROM dbo.AuditLogs ORDER BY Id DESC;` | One `AuditLogs` row with `Action = 'Update'`, `EntityType = 'Appointment'`, and matching `EntityId`. | | | | |
| **VT-D02** | `TH-D02` | 1. Inspect the row created in VT-D01:<br>`SELECT TOP 1 Id, Action, EntityId, OldValues, NewValues FROM dbo.AuditLogs WHERE Action = 'Update' ORDER BY Id DESC;` | `OldValues` is `{"Status":"Pending"}` and `NewValues` is `{"Status":"Cancelled"}` (only changed fields). | | | | |
| **VT-D03** | `TH-D03`, `POL-AUDT-03`, `POL-AUDT-06` | 1. Inspect actor & time columns for the VT-D01 row:<br>`SELECT TOP 1 Id, UserId, UserName, IpAddress, TimestampUtc, GETUTCDATE() AS CurrentUtc FROM dbo.AuditLogs ORDER BY Id DESC;` | `UserId` (AspNetUsers GUID), `UserName` (admin username/email), `IpAddress` (`127.0.0.1` or `::1`), and `TimestampUtc` matching `CurrentUtc`. | | | | |
| **VT-D04** | `TH-D04` | 1. Create an appointment via **Book** (`/User/Appointment/Book`).<br>2. Modify an appointment via **Edit** (`/User/Appointment/Edit/{id}`).<br>3. Delete an appointment via **Delete** (`/User/Appointment/Delete/{id}`).<br>4. Run SQL:<br>`SELECT TOP 10 Id, Action, EntityType, EntityId, OldValues, NewValues, TimestampUtc FROM dbo.AuditLogs ORDER BY Id DESC;` | Three rows (`Create`, `Update`, `Delete`) with real `EntityId` values, captured centrally with no controller audit code. | | | | |
| **VT-D05** | `TH-D05` | 1. Check current appointment status:<br>`SELECT Id, Status FROM dbo.Appointments WHERE Id = <TARGET_ID>;`<br>2. Add failing check constraint in SSMS:<br>`ALTER TABLE dbo.AuditLogs ADD CONSTRAINT ck_test_fail CHECK (1 = 0);`<br>3. Try cancelling appointment `<TARGET_ID>` in the UI (and also try booking a new appointment).<br>4. Remove constraint:<br>`ALTER TABLE dbo.AuditLogs DROP CONSTRAINT ck_test_fail;`<br>5. Verify rollback:<br>`SELECT Id, Status FROM dbo.Appointments WHERE Id = <TARGET_ID>;`<br>`SELECT TOP 5 * FROM dbo.AuditLogs ORDER BY Id DESC;` | App throws an error; appointment status remains unchanged (and failed booking did not insert an appointment); no new `AuditLogs` row exists. | | | | |
| **VT-D06** | `TH-D06` | 1. In SSMS, attempt direct update and delete:<br>`UPDATE dbo.AuditLogs SET Action = 'Tampered' WHERE Id = (SELECT TOP 1 Id FROM dbo.AuditLogs);`<br>`DELETE FROM dbo.AuditLogs WHERE Id = (SELECT TOP 1 Id FROM dbo.AuditLogs);`<br>2. Confirm `AuditSaveChangesInterceptor.EnforceAppendOnlyAuditLogs` throws `InvalidOperationException("Audit records are append-only.")` if an `AuditLog` is tracked as `Modified` or `Deleted` in EF Core. | SSMS statements fail with error 51000 (`Audit records are append-only.`); existing `AuditLogs` rows remain intact. | | | | |
| **VT-D07** | `POL-AUDT-08` | 1. Run SQL across all audit rows:<br>`SELECT TOP 50 Id, Action, OldValues, NewValues FROM dbo.AuditLogs ORDER BY Id DESC;` | Only whitelisted appointment fields (`Status`, `Date`, `Time`, `Number`, `DoctorId`, `PatientId`) appear; zero passwords, tokens, keys, or patient PII (`Phone`, `Address`, `BloodGroup`, `EmergencyContact`, `Name`). | | | | |
