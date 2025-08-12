using ClickHouseSample.Domain;
using ClickHouseSample.Infrastructure.ClickHouse;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace ClickHouseSample.Tests.Infrastructure;

[Collection("Non-Parallel Tests")]
public class ProductRepositoryTests
{
    private ProductDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ProductDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Unique database for each test
            .Options;
        return new ProductDbContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldAddProduct()
    {
        // Arrange
        var dbContext = CreateInMemoryDbContext();
        var repository = new ProductRepository(dbContext);

        // Act
        var product = await repository.AddAsync("Test Product", TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(product);
        Assert.Equal("Test Product", product.Name);
        Assert.NotEqual(default, product.Id);
        Assert.NotEqual(default, product.CreatedAt);
    }

    [Fact]
    public async Task ListAsync_ShouldReturnProductsInOrder()
    {
        // Arrange
        var dbContext = CreateInMemoryDbContext();
        var repository = new ProductRepository(dbContext);
        await repository.AddAsync("Product 1", TestContext.Current.CancellationToken);
        await repository.AddAsync("Product 2", TestContext.Current.CancellationToken);

        // Act
        var products = await repository.ListAsync(TestContext.Current.CancellationToken).ToArrayAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(2, products.Length);
        Assert.Equal("Product 1", products[0].Name);
        Assert.Equal("Product 2", products[1].Name);
    }
}
