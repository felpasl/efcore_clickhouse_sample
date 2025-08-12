using ClickHouseSample.Application.Abstractions;
using ClickHouseSample.Domain;

namespace ClickHouseSample.Application.UseCases;

public class ListProductsUseCase : IListProductsUseCase
{
    private readonly IProductRepository _repo;

    public ListProductsUseCase(IProductRepository repo) => _repo = repo;

    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default)
        => _repo.ListAsync(ct);
}
