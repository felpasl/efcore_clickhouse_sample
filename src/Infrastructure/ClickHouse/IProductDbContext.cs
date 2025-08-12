using ClickHouseSample.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClickHouseSample.Infrastructure.ClickHouse;

public interface IProductDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
