using Cojonux.Application.Common.Interfaces;
using Cojonux.Domain.Common;
using Cojonux.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cojonux.Infrastructure.Context;

public class CojonuxDbContext : DbContext, IApplicationDbContext
{
    public static readonly string DatabaseName = "CojonuxDB";

    public CojonuxDbContext(DbContextOptions<CojonuxDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultContainer(DatabaseName);

        modelBuilder.Ignore<DomainEvent>();

        modelBuilder.Entity<Employee>()
            .ToContainer("Employees")
            .HasPartitionKey(x => x.Id)
            .HasNoDiscriminator();

        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}