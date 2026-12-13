using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class ShiftBreakConfiguration : IEntityTypeConfiguration<ShiftBreak>
{
    public void Configure(EntityTypeBuilder<ShiftBreak> builder)
    {
        builder.Property(b => b.Name).HasMaxLength(100);

        builder.HasOne<Shift>()
            .WithMany()
            .HasForeignKey(b => b.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new ShiftBreak { Id = 1, ShiftId = 1, Name = "Comida", StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(10, 30)},
            new ShiftBreak { Id = 2, ShiftId = 2, Name = "Comida", StartTime = new TimeOnly(18, 0), EndTime = new TimeOnly(18, 30)},
            new ShiftBreak { Id = 3, ShiftId = 3, Name = "Comida", StartTime = new TimeOnly(2, 0), EndTime = new TimeOnly(2, 30)}
        );
    }   
}