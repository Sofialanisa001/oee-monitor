using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class HourlyAggregateConfiguration : IEntityTypeConfiguration<HourlyAggregate>
{
    public void Configure(EntityTypeBuilder<HourlyAggregate> builder)
    {
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_hourly_aggregates_planned_sec", "planned_sec BETWEEN 0 AND 3600");
            t.HasCheckConstraint("ck_hourly_aggregates_downtime_sec", "downtime_sec BETWEEN 0 AND planned_sec");
            t.HasCheckConstraint("ck_hourly_aggregates_counts", "total_count >= 0 AND bad_count >= 0");
        });

        builder.HasIndex(a => new { a.MachineId, a.HourStart }).IsUnique();  // una fila por máquina y hora

        builder.HasOne<Machine>()
            .WithMany()
            .HasForeignKey(a => a.MachineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Shift>()
            .WithMany()
            .HasForeignKey(a => a.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}