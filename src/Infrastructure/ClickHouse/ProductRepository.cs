using ClickHouseSample.Application.Abstractions;
using ClickHouseSample.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClickHouseSample.Infrastructure.ClickHouse;

public class ProductRepository : IProductRepository
{
    private readonly IProductDbContext _db; // Use interface for testability
    public ProductRepository(IProductDbContext db) => _db = db;

    public async Task<Product> AddAsync(string name, CancellationToken ct = default)
    {
        var product = new Product { Id = Guid.NewGuid(), Name = name, CreatedAt = DateTime.UtcNow };
        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);

        // Re-read to pick up DB default for created_at
        var saved = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == product.Id, ct);
        return saved ?? product;
    }

    public async IAsyncEnumerable<Product> ListAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        await foreach (var p in _db.Products.AsNoTracking().OrderBy(p => p.CreatedAt).AsAsyncEnumerable().WithCancellation(ct))
            yield return p;
    }
}
