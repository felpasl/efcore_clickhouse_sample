using ClickHouseSample.Application.Abstractions;
using ClickHouseSample.Domain;

namespace ClickHouseSample.Application.UseCases;

public class AddProductUseCase : IAddProductUseCase
{
    private readonly IProductRepository _repo;

    public AddProductUseCase(IProductRepository repo) => _repo = repo;

    public Task<Product> ExecuteAsync(string name, CancellationToken ct = default)
        => _repo.AddAsync(name, ct);
}
