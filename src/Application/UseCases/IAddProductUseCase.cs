using ClickHouseSample.Domain;

namespace ClickHouseSample.Application.UseCases;

public interface IAddProductUseCase
{
    Task<Product> ExecuteAsync(string name, CancellationToken ct = default);
}
