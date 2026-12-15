using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Models.Models;
using System.Globalization;
using System.Runtime.CompilerServices;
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
        private readonly ConditionalWeakTable<DbContext, PendingAuditState> _pendingStates = new();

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
                PrepareAuditEntries(eventData.Context, async: false, CancellationToken.None)
                    .GetAwaiter()
                    .GetResult();
            }

            return base.SavingChanges(eventData, result);
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is not null)
            {
                await PrepareAuditEntries(eventData.Context, async: true, cancellationToken);
            }

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
        {
            if (eventData.Context is not null)
            {
                PersistPendingCreateAudits(eventData.Context, async: false, CancellationToken.None)
                    .GetAwaiter()
                    .GetResult();
            }

            return base.SavedChanges(eventData, result);
        }

        public override async ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is not null)
            {
                await PersistPendingCreateAudits(eventData.Context, async: true, cancellationToken);
            }

            return await base.SavedChangesAsync(eventData, result, cancellationToken);
        }

        public override void SaveChangesFailed(DbContextErrorEventData eventData)
        {
            if (eventData.Context is not null)
            {
                RollbackOwnedTransactionOnFailure(eventData.Context, async: false)
                    .GetAwaiter()
                    .GetResult();
            }

            base.SaveChangesFailed(eventData);
        }

        public override async Task SaveChangesFailedAsync(
            DbContextErrorEventData eventData,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is not null)
            {
                await RollbackOwnedTransactionOnFailure(eventData.Context, async: true);
            }

            await base.SaveChangesFailedAsync(eventData, cancellationToken);
        }

        private async Task PrepareAuditEntries(
            DbContext context,
            bool async,
            CancellationToken cancellationToken)
        {
            EnforceAppendOnlyAuditLogs(context);

            if (_pendingStates.TryGetValue(context, out var existingState) && existingState.IsSavingAudit)
            {
                return;
            }

            var entries = context.ChangeTracker.Entries<Appointment>()
                .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                .ToList();

            if (entries.Count == 0)
            {
                return;
            }

            var actor = CaptureActorContext();
            var pendingCreates = new List<PendingCreateEntry>();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Modified:
                    {
                        var auditLog = BuildUpdateAudit(entry, actor);
                        if (auditLog is not null)
                        {
                            context.Set<AuditLog>().Add(auditLog);
                        }
                        break;
                    }
                    case EntityState.Deleted:
                        context.Set<AuditLog>().Add(BuildDeleteAudit(entry, actor));
                        break;
                    case EntityState.Added:
                        pendingCreates.Add(new PendingCreateEntry(entry, actor));
                        break;
                }
            }

            if (pendingCreates.Count == 0)
            {
                return;
            }

            var state = _pendingStates.GetOrCreateValue(context);
            state.PendingCreates.AddRange(pendingCreates);

            // SC-D05: Added appointments do not have their database-generated Id until after
            // SaveChanges executes, so wrap both the Appointment INSERT and the deferred AuditLog
            // INSERT in one explicit transaction when no ambient transaction already exists.
            if (context.Database.CurrentTransaction is null && state.OwnedTransaction is null)
            {
                state.OwnedTransaction = async
                    ? await context.Database.BeginTransactionAsync(cancellationToken)
                    : context.Database.BeginTransaction();
            }
        }

        private async Task PersistPendingCreateAudits(
            DbContext context,
            bool async,
            CancellationToken cancellationToken)
        {
            if (!_pendingStates.TryGetValue(context, out var state)
                || state.IsSavingAudit
                || state.PendingCreates.Count == 0)
            {
                return;
            }

            try
            {
                state.IsSavingAudit = true;

                foreach (var pending in state.PendingCreates)
                {
                    context.Set<AuditLog>().Add(BuildCreateAudit(pending.Entry, pending.Actor));
                }

                if (async)
                {
                    await context.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    context.SaveChanges();
                }

                if (state.OwnedTransaction is not null)
                {
                    if (async)
                    {
                        await state.OwnedTransaction.CommitAsync(cancellationToken);
                    }
                    else
                    {
                        state.OwnedTransaction.Commit();
                    }
                }
            }
            catch
            {
                if (state.OwnedTransaction is not null)
                {
                    try
                    {
                        if (async)
                        {
                            await state.OwnedTransaction.RollbackAsync(CancellationToken.None);
                        }
                        else
                        {
                            state.OwnedTransaction.Rollback();
                        }
                    }
                    catch
                    {
                        // Preserve original exception when rollback fails.
                    }
                }

                throw;
            }
            finally
            {
                state.IsSavingAudit = false;
                state.PendingCreates.Clear();

                if (state.OwnedTransaction is not null)
                {
                    if (async)
                    {
                        await state.OwnedTransaction.DisposeAsync();
                    }
                    else
                    {
                        state.OwnedTransaction.Dispose();
                    }

                    state.OwnedTransaction = null;
                }

                _pendingStates.Remove(context);
            }
        }

        private async Task RollbackOwnedTransactionOnFailure(DbContext context, bool async)
        {
            if (!_pendingStates.TryGetValue(context, out var state) || state.IsSavingAudit)
            {
                return;
            }

            try
            {
                if (state.OwnedTransaction is not null)
                {
                    try
                    {
                        if (async)
                        {
                            await state.OwnedTransaction.RollbackAsync(CancellationToken.None);
                        }
                        else
                        {
                            state.OwnedTransaction.Rollback();
                        }
                    }
                    catch
                    {
                        // Preserve original SaveChanges exception.
                    }
                }
            }
            finally
            {
                state.PendingCreates.Clear();

                if (state.OwnedTransaction is not null)
                {
                    if (async)
                    {
                        await state.OwnedTransaction.DisposeAsync();
                    }
                    else
                    {
                        state.OwnedTransaction.Dispose();
                    }

                    state.OwnedTransaction = null;
                }

                _pendingStates.Remove(context);
            }
        }

        private static void EnforceAppendOnlyAuditLogs(DbContext context)
        {
            foreach (var auditEntry in context.ChangeTracker.Entries<AuditLog>())
            {
                if (auditEntry.State is EntityState.Modified or EntityState.Deleted)
                {
                    throw new InvalidOperationException("Audit records are append-only.");
                }
            }
        }

        private static AuditLog BuildCreateAudit(
            EntityEntry<Appointment> entry,
            ActorContext actor)
        {
            var newValues = new Dictionary<string, object?>(StringComparer.Ordinal);
            foreach (var propertyName in AppointmentAuditWhitelist)
            {
                newValues[propertyName] = entry.CurrentValues[propertyName];
            }

            return new AuditLog
            {
                UserId = actor.UserId,
                UserName = actor.UserName,
                Action = "Create",
                EntityType = nameof(Appointment),
                EntityId = entry.Entity.Id.ToString(CultureInfo.InvariantCulture),
                OldValues = null,
                NewValues = JsonSerializer.Serialize(newValues),
                IpAddress = actor.IpAddress,
                TimestampUtc = actor.TimestampUtc
            };
        }

        private static AuditLog? BuildUpdateAudit(
            EntityEntry<Appointment> entry,
            ActorContext actor)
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
                UserId = actor.UserId,
                UserName = actor.UserName,
                Action = "Update",
                EntityType = nameof(Appointment),
                EntityId = entry.Entity.Id.ToString(CultureInfo.InvariantCulture),
                OldValues = JsonSerializer.Serialize(oldValues),
                NewValues = JsonSerializer.Serialize(newValues),
                IpAddress = actor.IpAddress,
                TimestampUtc = actor.TimestampUtc
            };
        }

        private static AuditLog BuildDeleteAudit(
            EntityEntry<Appointment> entry,
            ActorContext actor)
        {
            var oldValues = new Dictionary<string, object?>(StringComparer.Ordinal);
            foreach (var propertyName in AppointmentAuditWhitelist)
            {
                oldValues[propertyName] = entry.OriginalValues[propertyName];
            }

            return new AuditLog
            {
                UserId = actor.UserId,
                UserName = actor.UserName,
                Action = "Delete",
                EntityType = nameof(Appointment),
                EntityId = entry.Entity.Id.ToString(CultureInfo.InvariantCulture),
                OldValues = JsonSerializer.Serialize(oldValues),
                NewValues = null,
                IpAddress = actor.IpAddress,
                TimestampUtc = actor.TimestampUtc
            };
        }

        private ActorContext CaptureActorContext()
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

            return new ActorContext(userId, userName, ipAddress, DateTime.UtcNow);
        }

        private sealed record ActorContext(
            string UserId,
            string UserName,
            string? IpAddress,
            DateTime TimestampUtc);

        private sealed record PendingCreateEntry(
            EntityEntry<Appointment> Entry,
            ActorContext Actor);

        private sealed class PendingAuditState
        {
            public bool IsSavingAudit { get; set; }
            public IDbContextTransaction? OwnedTransaction { get; set; }
            public List<PendingCreateEntry> PendingCreates { get; } = new();
        }
    }
}
