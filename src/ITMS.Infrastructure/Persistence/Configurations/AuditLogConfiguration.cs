// ITMS.Infrastructure/Persistence/Configurations/AuditLogConfiguration.cs
using ITMS.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITMS.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("AuditLogs");
        b.HasKey(x => x.Id);
        b.Property(x => x.EntityName).HasMaxLength(200).IsRequired();
        b.Property(x => x.EntityId).HasMaxLength(100).IsRequired();
        b.Property(x => x.Action).HasMaxLength(20).IsRequired();
        b.Property(x => x.PerformedBy).HasMaxLength(200);
        b.HasIndex(x => new { x.EntityName, x.EntityId });   // fast "history for this asset" lookups
        b.HasIndex(x => x.TimestampUtc);
    }
}