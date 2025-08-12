using ClickHouseSample.Domain;

namespace ClickHouseSample.Application.UseCases;

public interface IListProductsUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default);
}
