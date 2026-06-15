using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkflowEngine.Domain.Entities;

namespace WorkflowEngine.Infrastructure.Persistence.Configurations;

public class WorkflowRequestConfiguration : IEntityTypeConfiguration<WorkflowRequest>
{
    public void Configure(EntityTypeBuilder<WorkflowRequest> b)
    {
        b.ToTable("WorkflowRequests");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.RequesterUserName).IsRequired().HasMaxLength(100);
        b.Property(x => x.CurrentState).HasConversion<int>();
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasMany(x => x.Transitions)
            .WithOne(t => t.Request!)
            .HasForeignKey(t => t.RequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
