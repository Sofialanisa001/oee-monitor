using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Sku).HasMaxLength(50);
        builder.Property(p => p.Name).HasMaxLength(100);
        builder.HasIndex(p => p.Sku).IsUnique();

        builder.HasData(
            new Product { Id = 1, Sku = "TAP-28MM", Name = "Tapa 28 mm" },
            new Product { Id = 2, Sku = "TAP-38MM", Name = "Tapa 38 mm" },
            new Product { Id = 3, Sku = "PRE-500", Name = "Preforma 500 ml" }
        );
    }
}