using ClickHouseSample.Domain;

namespace ClickHouseSample.Application.Abstractions;

public interface IProductRepository
{
    Task<Product> AddAsync(string name, CancellationToken ct = default);
    IAsyncEnumerable<Product> ListAsync(CancellationToken ct = default);
}
