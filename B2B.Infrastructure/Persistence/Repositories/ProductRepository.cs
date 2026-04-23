using B2B.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace B2B.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        => await context.Products
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(ct)
            .ContinueWith<IReadOnlyList<Product>>(t => t.Result, ct);

    public async Task<bool> SkuExistsAsync(string sku, CancellationToken ct = default)
        => await context.Products.AnyAsync(p => p.Sku.Value == sku.ToUpperInvariant(), ct);

    public async Task AddAsync(Product product, CancellationToken ct = default)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync(ct);
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> BrowseAsync(
        string? searchTerm,
        string? category,
        string sortBy = "name",
        bool ascending = true,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = context.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(p => EF.Functions.Like(p.Name, $"%{searchTerm}%"));

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);

        var totalCount = await query.CountAsync(ct);

        query = (sortBy.ToLowerInvariant(), ascending) switch
        {
            ("price", true) => query.OrderBy(p => p.UnitPrice),
            ("price", false) => query.OrderByDescending(p => p.UnitPrice),
            ("quantity", true) => query.OrderBy(p => p.AvailableQuantity),
            ("quantity", false) => query.OrderByDescending(p => p.AvailableQuantity),
            (_, true) => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.Name)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }
}