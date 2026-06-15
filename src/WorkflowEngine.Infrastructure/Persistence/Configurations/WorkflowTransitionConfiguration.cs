using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkflowEngine.Domain.Entities;

namespace WorkflowEngine.Infrastructure.Persistence.Configurations;

public class WorkflowTransitionConfiguration : IEntityTypeConfiguration<WorkflowTransition>
{
    public void Configure(EntityTypeBuilder<WorkflowTransition> b)
    {
        b.ToTable("WorkflowTransitions");
        b.HasKey(x => x.Id);
        b.Property(x => x.FromState).HasConversion<int>();
        b.Property(x => x.ToState).HasConversion<int>();
        b.Property(x => x.Action).HasConversion<int>();
        b.Property(x => x.ActorUserName).IsRequired().HasMaxLength(100);
        b.Property(x => x.ActorGroup).IsRequired().HasMaxLength(100);
        b.Property(x => x.Comment).HasMaxLength(1000);
        // Optimizes the audit-trail read path (history ordered by time per request).
        b.HasIndex(x => new { x.RequestId, x.TimestampUtc });
    }
}
