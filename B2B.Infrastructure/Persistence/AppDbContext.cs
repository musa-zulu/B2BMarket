using B2B.Domain.Common;
using B2B.Domain.Orders;
using B2B.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace B2B.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
        : DbContext(options), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}