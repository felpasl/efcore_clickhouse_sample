using ClickHouse.EntityFrameworkCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ClickHouseSample.Infrastructure.ClickHouse;

public class ProductDbContextFactory : IDesignTimeDbContextFactory<ProductDbContext>
{
    public ProductDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ProductDbContext>();
        var connectionString = "Host=db;Port=8123;Database=default;Username=clickhouse;Password=clickhouse";
        optionsBuilder.UseClickHouse(connectionString);

        return new ProductDbContext(optionsBuilder.Options);
    }
}
