using ClickHouseSample.Application;
using ClickHouseSample.Application.UseCases;
using ClickHouseSample.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore; // Add this directive

var connectionString =
    Environment.GetEnvironmentVariable("CLICKHOUSE_CONNECTION_STRING")
    ?? "Host=db;Port=8123;Database=default;Username=clickhouse;Password=clickhouse";

var services = new ServiceCollection()
    .AddInfrastructure(connectionString)
    .AddApplication()
    .BuildServiceProvider();

// Apply migrations at startup
using (var scope = services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ClickHouseSample.Infrastructure.ClickHouse.ProductDbContext>();
    await dbContext.Database.MigrateAsync(); // MigrateAsync is now available
}

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (s, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

while (!cts.IsCancellationRequested)
{
    Console.WriteLine();
    Console.WriteLine("Select an option:");
    Console.WriteLine("  1) Add product");
    Console.WriteLine("  2) List products");
    Console.WriteLine("  0) Exit");
    Console.Write("Choice: ");
    var choice = Console.ReadLine();

    if (string.Equals(choice, "0", StringComparison.OrdinalIgnoreCase))
        break;

    switch (choice)
    {
        case "1":
        {
            Console.Write("Enter product name: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                break;
            }

            using var scope = services.CreateScope();
            var uc = scope.ServiceProvider.GetRequiredService<IAddProductUseCase>();
            var p = await uc.ExecuteAsync(name.Trim(), cts.Token);
            Console.WriteLine($"{p.Id} | {p.Name} | {p.CreatedAt:O}");
            break;
        }
        case "2":
        {
            using var scope = services.CreateScope();
            var uc = scope.ServiceProvider.GetRequiredService<IListProductsUseCase>();
            await foreach (var p in uc.ExecuteAsync(cts.Token))
                Console.WriteLine($"{p.Id} | {p.Name} | {p.CreatedAt:O}");
            break;
        }
        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}

Console.WriteLine("Bye!");
