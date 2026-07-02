// AuditLog.cs
namespace ITMS.Domain.Common;

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntityName { get; set; } = default!;
    public string EntityId { get; set; } = default!;
    public string Action { get; set; } = default!;        // Insert | Update | Delete
    public string? ChangesJson { get; set; }              // { "Status": { "old": "Open", "new": "Closed" } }
    public string? PerformedBy { get; set; }
    public DateTime TimestampUtc { get; set; }
}