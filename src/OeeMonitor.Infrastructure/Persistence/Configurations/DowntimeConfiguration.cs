using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class DowntimeConfiguration : IEntityTypeConfiguration<Downtime>
{
    public void Configure(EntityTypeBuilder<Downtime> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint(
            "ck_downtimes_ended_after_started",
            "ended_at IS NULL OR ended_at > started_at"));

        builder.HasIndex(d => new { d.MachineId, d.StartedAt }).IsUnique();

        // Concurrencia optimista con la columna de sistema xmin de PostgreSQL.
        builder.Property<uint>("Version").IsRowVersion();

        builder.HasOne<Machine>()
            .WithMany()
            .HasForeignKey(d => d.MachineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DowntimeReason>()
            .WithMany()
            .HasForeignKey(d => d.ReasonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(d => d.ClassifiedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}