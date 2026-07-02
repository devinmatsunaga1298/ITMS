// ITMS.Infrastructure/Persistence/Interceptors/AuditInterceptor.cs
using System.Text.Json;
using ITMS.Application.Common;
using ITMS.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ITMS.Infrastructure.Persistence.Interceptors;

public class AuditInterceptor(ICurrentUserService currentUser) : SaveChangesInterceptor
{
    private readonly List<PendingAudit> _pending = [];

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        var ctx = eventData.Context;
        if (ctx is null) return base.SavingChangesAsync(eventData, result, ct);

        var now = DateTime.UtcNow;
        var user = currentUser.UserName ?? currentUser.UserId ?? "system";
        _pending.Clear();

        foreach (var entry in ctx.ChangeTracker.Entries())
        {
            // Never audit the audit table itself -> this is what stops recursion.
            if (entry.Entity is AuditLog) continue;

            // 1. Stamp audit fields on BaseEntity
            if (entry.Entity is BaseEntity be)
            {
                if (entry.State == EntityState.Added)
                {
                    be.CreatedAtUtc = now;
                    be.CreatedBy = user;
                }
                else if (entry.State == EntityState.Modified)
                {
                    be.UpdatedAtUtc = now;
                    be.UpdatedBy = user;
                }
            }

            // 2. Convert hard delete -> soft delete
            if (entry.State == EntityState.Deleted && entry.Entity is ISoftDeletable sd)
            {
                entry.State = EntityState.Modified;
                sd.IsDeleted = true;
                sd.DeletedAtUtc = now;
                sd.DeletedBy = user;
            }

            // 3. Capture a pending audit record for anything that changed
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                _pending.Add(new PendingAudit(entry, user, now));
        }

        return base.SavingChangesAsync(eventData, result, ct);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken ct = default)
    {
        var ctx = eventData.Context;
        if (ctx is null || _pending.Count == 0)
            return await base.SavedChangesAsync(eventData, result, ct);

        var logs = _pending.Select(p => p.ToAuditLog()).ToList();
        _pending.Clear();

        // This SaveChanges re-enters the interceptor, but every entry is an AuditLog,
        // which we skip above -> _pending stays empty -> no further recursion.
        ctx.Set<AuditLog>().AddRange(logs);
        await ctx.SaveChangesAsync(ct);

        return await base.SavedChangesAsync(eventData, result, ct);
    }
}