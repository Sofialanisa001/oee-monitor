using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Username).HasMaxLength(50);
        builder.Property(u => u.PasswordHash).HasMaxLength(200);
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(u => u.Username).IsUnique();

        builder.HasData( // cuentas de demostración
            new User
            {
                Id = 1,
                Username = "operador",
                PasswordHash = "AQAAAAIAAYagAAAAEE0llU/E/pAQ+SqlBZN3GN8ie5SVkcD5NgpovlEue2eixE0VLzuYo0dWQ9DJOWqYgQ==", //operador-demo-2026
                Role = UserRole.Operator
            },
            new User
            {
                Id = 2,
                Username = "supervisor",
                PasswordHash = "AQAAAAIAAYagAAAAEG8DrlAVHCHNKoLMJHH/GGSs2O3X0j/e8+lIrC+zcU8grbg/Cimgo7990S8fADwtDA==", //supervisor-demo-2026
                Role = UserRole.Supervisor
            });
    }
}