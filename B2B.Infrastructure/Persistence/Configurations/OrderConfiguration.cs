using B2B.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace B2B.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CustomerRef)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(o => o.CreatedDate).IsRequired();

        // Index for customer-scoped queries (customers viewing their own orders)
        builder.HasIndex(o => o.CustomerRef)
            .HasDatabaseName("IX_Orders_CustomerRef");

        builder.HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(o => o.Items)
                   .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Ignore computed property — not mapped
        builder.Ignore(o => o.TotalAmount);
    }
}
