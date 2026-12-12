using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class DowntimeReasonConfiguration : IEntityTypeConfiguration<DowntimeReason>
{
    public void Configure(EntityTypeBuilder<DowntimeReason> builder)
    {
        builder.Property(r => r.Code).HasMaxLength(50);
        builder.Property(r => r.Name).HasMaxLength(100);
        builder.Property(r => r.LossCategory).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(r => r.Code).IsUnique();

        builder.HasData(
            new DowntimeReason { Id = 1, Code = "AVR-MEC", Name = "Falla mecánica", LossCategory = LossCategory.Breakdown, IsPlanned = false },
            new DowntimeReason { Id = 2, Code = "AVR-ELE", Name = "Falla eléctrica", LossCategory = LossCategory.Breakdown, IsPlanned = false },
            new DowntimeReason { Id = 3, Code = "CAM-MOL", Name = "Cambio de molde", LossCategory = LossCategory.Setup, IsPlanned = true },
            new DowntimeReason { Id = 4, Code = "SIN-MAT", Name = "Falta de material", LossCategory = LossCategory.Starved, IsPlanned = false },
            new DowntimeReason { Id = 5, Code = "BLQ-SIG", Name = "Bloqueo por proceso siguiente", LossCategory = LossCategory.Blocked, IsPlanned = false });
    }
}