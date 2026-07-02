// ITMS.Infrastructure/Persistence/ItmsDbContext.cs
using System.Linq.Expressions;
using ITMS.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace ITMS.Infrastructure.Persistence;

public class ItmsDbContext(DbContextOptions<ItmsDbContext> options) : DbContext(options)
{
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    // Module DbSets get added here as each phase lands: Tickets, Assets, etc.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Pick up every IEntityTypeConfiguration<T> in this assembly automatically.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ItmsDbContext).Assembly);

        // Apply the soft-delete query filter to every ISoftDeletable entity.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType)) continue;

            var param = Expression.Parameter(entityType.ClrType, "e");
            var body = Expression.Equal(
                Expression.Property(param, nameof(ISoftDeletable.IsDeleted)),
                Expression.Constant(false));
            modelBuilder.Entity(entityType.ClrType)
                        .HasQueryFilter(Expression.Lambda(body, param));
        }

        base.OnModelCreating(modelBuilder);
    }
}