using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class LineConfiguration : IEntityTypeConfiguration<Line>
{
    public void Configure(EntityTypeBuilder<Line> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint(
            "ck_lines_minor_stop_threshold_sec_positive",
            "minor_stop_threshold_sec > 0"));

        builder.Property(l => l.Name).HasMaxLength(100);
        builder.HasIndex(l => l.Name).IsUnique();

        builder.HasOne<Machine>()
            .WithMany()
            .HasForeignKey(l => l.ConstraintMachineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Line { Id = 1, Name = "Inyección A" },
            new Line { Id = 2, Name = "Inyección B" }
        );
    }
}