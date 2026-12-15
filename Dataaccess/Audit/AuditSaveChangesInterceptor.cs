using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Models.Models;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;

namespace Dataaccess.Audit
{
    /// <summary>
    /// Centralized EF Core SaveChangesInterceptor that records audit entries for Appointment changes.
    /// </summary>
    public class AuditSaveChangesInterceptor : SaveChangesInterceptor
    {
        private const string SystemServiceAccount = "system-service";

        private static readonly string[] AppointmentAuditWhitelist =
        {
            nameof(Appointment.Status),
            nameof(Appointment.Date),
            nameof(Appointment.Time),
            nameof(Appointment.Number),
            nameof(Appointment.DoctorId),
            nameof(Appointment.PatientId)
        };

        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditSaveChangesInterceptor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            if (eventData.Context is not null)
            {
                RecordImmediateAudits(eventData.Context);
            }

            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is not null)
            {
                RecordImmediateAudits(eventData.Context);
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void RecordImmediateAudits(DbContext context)
        {
            var entries = context.ChangeTracker.Entries<Appointment>()
                .Where(e => e.State is EntityState.Modified or EntityState.Deleted)
                .ToList();

            if (entries.Count == 0)
            {
                return;
            }

            var (userId, userName, ipAddress, timestampUtc) = CaptureActorContext();

            foreach (var entry in entries)
            {
                var auditLog = entry.State == EntityState.Deleted
                    ? BuildDeleteAudit(entry, userId, userName, ipAddress, timestampUtc)
                    : BuildUpdateAudit(entry, userId, userName, ipAddress, timestampUtc);

                if (auditLog is not null)
                {
                    context.Set<AuditLog>().Add(auditLog);
                }
            }
        }

        private static AuditLog? BuildUpdateAudit(
            EntityEntry<Appointment> entry,
            string userId,
            string userName,
            string? ipAddress,
            DateTime timestampUtc)
        {
            var oldValues = new Dictionary<string, object?>(StringComparer.Ordinal);
            var newValues = new Dictionary<string, object?>(StringComparer.Ordinal);

            // _db.Update(entity) marks every property Modified; compare OriginalValues vs CurrentValues
            // so only actually changed whitelisted fields are audited.
            foreach (var propertyName in AppointmentAuditWhitelist)
            {
                var original = entry.OriginalValues[propertyName];
                var current = entry.CurrentValues[propertyName];

                if (!Equals(original, current))
                {
                    oldValues[propertyName] = original;
                    newValues[propertyName] = current;
                }
            }

            if (oldValues.Count == 0)
            {
                return null;
            }

            return new AuditLog
            {
                UserId = userId,
                UserName = userName,
                Action = "Update",
                EntityType = nameof(Appointment),
                EntityId = entry.Entity.Id.ToString(CultureInfo.InvariantCulture),
                OldValues = JsonSerializer.Serialize(oldValues),
                NewValues = JsonSerializer.Serialize(newValues),
                IpAddress = ipAddress,
                TimestampUtc = timestampUtc
            };
        }

        private static AuditLog BuildDeleteAudit(
            EntityEntry<Appointment> entry,
            string userId,
            string userName,
            string? ipAddress,
            DateTime timestampUtc)
        {
            var oldValues = new Dictionary<string, object?>(StringComparer.Ordinal);
            foreach (var propertyName in AppointmentAuditWhitelist)
            {
                oldValues[propertyName] = entry.OriginalValues[propertyName];
            }

            return new AuditLog
            {
                UserId = userId,
                UserName = userName,
                Action = "Delete",
                EntityType = nameof(Appointment),
                EntityId = entry.Entity.Id.ToString(CultureInfo.InvariantCulture),
                OldValues = JsonSerializer.Serialize(oldValues),
                NewValues = null,
                IpAddress = ipAddress,
                TimestampUtc = timestampUtc
            };
        }

        private (string UserId, string UserName, string? IpAddress, DateTime TimestampUtc) CaptureActorContext()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var user = httpContext?.User;

            string userId;
            string userName;
            if (user?.Identity?.IsAuthenticated == true)
            {
                userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? user.Identity.Name
                    ?? SystemServiceAccount;
                userName = user.Identity.Name
                    ?? userId;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    userId = SystemServiceAccount;
                }

                if (string.IsNullOrWhiteSpace(userName))
                {
                    userName = SystemServiceAccount;
                }
            }
            else
            {
                userId = SystemServiceAccount;
                userName = SystemServiceAccount;
            }

            string? ipAddress = null;
            var remoteIp = httpContext?.Connection?.RemoteIpAddress;
            if (remoteIp is not null)
            {
                if (remoteIp.IsIPv4MappedToIPv6)
                {
                    remoteIp = remoteIp.MapToIPv4();
                }

                ipAddress = remoteIp.ToString();
            }

            return (userId, userName, ipAddress, DateTime.UtcNow);
        }
    }
}
