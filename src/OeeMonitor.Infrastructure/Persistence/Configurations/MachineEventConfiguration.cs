using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class MachineEventConfiguration : IEntityTypeConfiguration<MachineEvent>
{
    public void Configure(EntityTypeBuilder<MachineEvent> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint(
            "ck_machine_events_quantity",
            "(type IN ('Produced', 'Rejected') AND quantity IS NOT NULL AND quantity > 0) OR (type NOT IN ('Produced', 'Rejected') AND quantity IS NULL)"));

        builder.ToTable(t => t.HasCheckConstraint(
            "ck_machine_events_product_id",
            "(type = 'ProductChanged' AND product_id IS NOT NULL) OR (type <> 'ProductChanged' AND product_id IS NULL)"));

        builder.Property(m => m.Type)
            .HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(m => m.SourceEventId).IsUnique();  // idempotencia

        builder.HasIndex(m => new { m.MachineId, m.OccurredAt });  // casi todas las consultas filtran por máquina y rango de tiempo

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Machine>()
            .WithMany()
            .HasForeignKey(m => m.MachineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(m => m.RecordedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}