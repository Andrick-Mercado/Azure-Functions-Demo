using Microsoft.EntityFrameworkCore;
using Cojonux.Domain.Entities;

namespace Cojonux.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    //DbSet<TodoList> TodoLists { get; set; }

    //DbSet<TodoItem> TodoItems { get; set; }

    DbSet<Employee> Employees { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}