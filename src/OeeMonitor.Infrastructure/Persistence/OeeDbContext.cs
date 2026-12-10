using Microsoft.EntityFrameworkCore;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence;

public class OeeDbContext : DbContext
{
    public OeeDbContext(DbContextOptions<OeeDbContext> options) : base(options)
    {}

    public DbSet<Line> Lines => Set<Line>();
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<MachineEvent> MachineEvents => Set<MachineEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OeeDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }   
}