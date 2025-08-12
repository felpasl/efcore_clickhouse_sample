using ClickHouse.EntityFrameworkCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClickHouseSample.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, bool isTestEnvironment = false)
    {
        services.AddDbContext<ClickHouse.ProductDbContext>(options =>
        {
            if (isTestEnvironment)
            {
                options.UseInMemoryDatabase("TestDatabase");
            }
            else
            {
                options.UseClickHouse(connectionString);
            }
        });
        services.AddScoped<Application.Abstractions.IProductRepository, ClickHouse.ProductRepository>();
        return services;
    }
}
