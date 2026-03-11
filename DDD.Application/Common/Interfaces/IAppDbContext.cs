using DDD.Domain.User;
using DDD.Domain.User.Taskitem;
using Microsoft.EntityFrameworkCore;

namespace DDD.Application.Common.Interfaces;

public interface IAppDbContext
{
    public DbSet<User> Users { get; }
    public DbSet<TaskItem> TaskItems { get; }
    public DbSet<TaskItemUser> TaskItemUsers { get; }  

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}