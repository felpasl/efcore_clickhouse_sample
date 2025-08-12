namespace ClickHouseSample.Application.Abstractions;

public interface IDatabaseInitializer
{
    Task EnsureSchemaAsync(CancellationToken ct = default);
}
