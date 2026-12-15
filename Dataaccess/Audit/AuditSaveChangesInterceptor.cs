using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Models.Models;
using System.Globalization;

namespace Dataaccess.Audit
{
    /// <summary>
    /// Centralized EF Core SaveChangesInterceptor that records audit entries for Appointment changes.
    /// </summary>
    public class AuditSaveChangesInterceptor : SaveChangesInterceptor
    {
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

            foreach (var entry in entries)
            {
                var action = entry.State == EntityState.Deleted ? "Delete" : "Update";
                context.Set<AuditLog>().Add(new AuditLog
                {
                    Action = action,
                    EntityType = nameof(Appointment),
                    EntityId = entry.Entity.Id.ToString(CultureInfo.InvariantCulture),
                    TimestampUtc = DateTime.UtcNow
                });
            }
        }
    }
}
