using ClickHouseSample.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace ClickHouseSample.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAddProductUseCase, AddProductUseCase>();
        services.AddScoped<IListProductsUseCase, ListProductsUseCase>();
        return services;
    }
}
