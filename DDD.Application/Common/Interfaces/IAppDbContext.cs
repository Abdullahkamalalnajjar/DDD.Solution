namespace DDD.Application.Common.Interfaces;

public interface IAppDbContext
{
    //  public DbSet<Customer> Customers { get; }


    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}