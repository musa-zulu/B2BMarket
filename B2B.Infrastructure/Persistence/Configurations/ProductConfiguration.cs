using B2B.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace B2B.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .HasMaxLength(200)
            .IsRequired();

        // Owned value object: Sku
        builder.OwnsOne(p => p.Sku, sku =>
        {
            sku.Property(s => s.Value)
                .HasColumnName("Sku")
                .HasMaxLength(50)
                .IsRequired();

            // Unique index on SKU for fast lookups and deduplication
            sku.HasIndex(s => s.Value)
                .IsUnique()
                .HasDatabaseName("IX_Products_Sku");
        });

        // Owned value object: UnitPrice (Money)
        builder.OwnsOne(p => p.UnitPrice, price =>
        {
            price.Property(m => m.Amount)
                .HasColumnName("UnitPrice")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // Index for price-based sorting at scale
            price.HasIndex(m => m.Amount)
                .HasDatabaseName("IX_Products_UnitPrice");
        });

        builder.Property(p => p.AvailableQuantity).IsRequired();

        builder.Property(p => p.Category)
            .HasMaxLength(100);

        // Index for category filtering — covering index adds Name for sort
        builder.HasIndex(p => new { p.Category, p.Name })
            .HasDatabaseName("IX_Products_Category_Name");

        // Optimistic concurrency via SQL Server rowversion
        builder.Property(p => p.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();
    }
}
