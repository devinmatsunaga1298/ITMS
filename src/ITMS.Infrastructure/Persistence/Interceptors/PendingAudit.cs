// PendingAudit.cs (same folder)
using System.Text.Json;
using ITMS.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ITMS.Infrastructure.Persistence.Interceptors;

internal sealed class PendingAudit(EntityEntry entry, string user, DateTime whenUtc)
{
    public AuditLog ToAuditLog()
    {
        var action = entry.State switch
        {
            EntityState.Added    => AuditAction.Insert,
            EntityState.Deleted  => AuditAction.Delete,
            _                    => AuditAction.Update
        };

        var changes = new Dictionary<string, object?>();
        foreach (var prop in entry.Properties)
        {
            if (action == AuditAction.Update && !prop.IsModified) continue;
            changes[prop.Metadata.Name] = action switch
            {
                AuditAction.Insert => new { @new = prop.CurrentValue },
                AuditAction.Delete => new { old = prop.OriginalValue },
                _                  => new { old = prop.OriginalValue, @new = prop.CurrentValue }
            };
        }

        var keyValue = entry.Metadata.FindPrimaryKey()!
            .Properties.Select(p => entry.Property(p.Name).CurrentValue?.ToString())
            .FirstOrDefault();

        return new AuditLog
        {
            EntityName   = entry.Entity.GetType().Name,
            EntityId     = keyValue ?? "unknown",
            Action       = action.ToString(),
            ChangesJson  = JsonSerializer.Serialize(changes),
            PerformedBy  = user,
            TimestampUtc = whenUtc
        };
    }
}