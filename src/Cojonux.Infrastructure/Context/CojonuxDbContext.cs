using Cojonux.Application.Common.Interfaces;
using Cojonux.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cojonux.Infrastructure.Context;

public class CojonuxDbContext : DbContext, IApplicationDbContext
{
    public static readonly string DatabaseName = "CojonuxDB";

    public CojonuxDbContext(DbContextOptions<CojonuxDbContext> options) : base(options)
    {
    }

    public DbSet<TodoList> TodoLists { get; set; }
    public DbSet<TodoItem> TodoItems { get; set; }
    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultContainer(DatabaseName);

        modelBuilder.Entity<TodoList>()
            .ToContainer("TodoLists")
            .HasPartitionKey(x => x.Id);

        modelBuilder.Entity<TodoItem>()
            .ToContainer("TodoItems")
            .HasPartitionKey(x => x.Id);

        modelBuilder.Entity<Employee>()
            .ToContainer("Employees")
            .HasPartitionKey(x => x.Id);

        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}