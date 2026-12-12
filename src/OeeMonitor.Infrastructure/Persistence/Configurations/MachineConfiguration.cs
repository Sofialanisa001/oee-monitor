using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class MachineConfiguration : IEntityTypeConfiguration<Machine>
{
    public void Configure(EntityTypeBuilder<Machine> builder)
    {
        builder.Property(m => m.Code).HasMaxLength(50);
        builder.Property(m => m.Name).HasMaxLength(100);
        builder.HasIndex(m => m.Code).IsUnique();

        builder.HasOne<Line>()
            .WithMany()
            .HasForeignKey(m => m.LineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Machine { Id = 1, Code = "PR-01", Name = "Prensa 1", LineId = 1 },
            new Machine { Id = 2, Code = "PR-02", Name = "Prensa 2", LineId = 1 },
            new Machine { Id = 3, Code = "PR-03", Name = "Prensa 3", LineId = 1 },
            new Machine { Id = 4, Code = "PR-04", Name = "Prensa 4", LineId = 2 },
            new Machine { Id = 5, Code = "PR-05", Name = "Prensa 5", LineId = 2 },
            new Machine { Id = 6, Code = "PR-06", Name = "Prensa 6", IsActive = false }
        );
    }
}