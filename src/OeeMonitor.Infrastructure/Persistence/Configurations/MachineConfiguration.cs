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
    }
}