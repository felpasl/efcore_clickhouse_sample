using ClickHouseSample.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClickHouseSample.Infrastructure.ClickHouse;

public class ProductDbContext : DbContext, IProductDbContext
{
    public DbSet<Product> Products => Set<Product>();

    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Product>();
        e.ToTable("products");
        e.HasKey(p => p.Id);
        e.Property(p => p.Id).HasColumnName("id");
        e.Property(p => p.Name).HasColumnName("name").IsRequired();
        e.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()")
            .ValueGeneratedOnAdd();
    }
}
