using ClickHouseSample.Application.UseCases;
using ClickHouseSample.Domain;
using ClickHouseSample.Infrastructure.ClickHouse;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace ClickHouseSample.Tests.UseCase;

[Collection("Non-Parallel Tests")]
public class UseCasesTests
{
    private ProductDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ProductDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Unique database for each test
            .Options;
        return new ProductDbContext(options);
    }

    [Fact]
    public async Task AddProductUseCase_ShouldAddProduct()
    {
        // Arrange
        var dbContext = CreateInMemoryDbContext();
        var repository = new ProductRepository(dbContext);
        var useCase = new AddProductUseCase(repository);

        // Act
        var product = await useCase.ExecuteAsync("Test Product", TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(product);
        Assert.Equal("Test Product", product.Name);
        Assert.NotEqual(default, product.Id);
        Assert.NotEqual(default, product.CreatedAt);
    }

    [Fact]
    public async Task ListProductsUseCase_ShouldReturnProductsInOrder()
    {
        // Arrange
        var dbContext = CreateInMemoryDbContext();
        var repository = new ProductRepository(dbContext);
        var useCase = new ListProductsUseCase(repository);
        await repository.AddAsync("Product 1", TestContext.Current.CancellationToken);
        await repository.AddAsync("Product 2", TestContext.Current.CancellationToken);

        // Act
        var products = await useCase.ExecuteAsync(TestContext.Current.CancellationToken).ToListAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(2, products.Count);
        Assert.Equal("Product 1", products[0].Name);
        Assert.Equal("Product 2", products[1].Name);
    }
}
