using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        builder.Property(s => s.Code).HasMaxLength(20);
        builder.Property(s => s.Name).HasMaxLength(100);

        builder.HasIndex(s => s.Code).IsUnique();

        builder.HasData(
            new Shift { Id = 1, Code = "T1", Name = "Matutino", StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(14, 0)},
            new Shift { Id = 2, Code = "T2", Name = "Vespertino", StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(22, 0)},
            new Shift { Id = 3, Code = "T3", Name = "Nocturno", StartTime = new TimeOnly(22, 0), EndTime = new TimeOnly(6, 0)}
        );
    }
}