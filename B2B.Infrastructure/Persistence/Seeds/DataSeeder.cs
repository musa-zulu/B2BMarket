using B2B.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace B2B.Infrastructure.Persistence.Seeds;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        var products = new[]
        {
            Product.Create("Wireless Mechanical Keyboard", "KBD-WL-001", 129.99m, 200, "Electronics"),
            Product.Create("Ergonomic Office Chair", "CHR-ERG-001", 399.00m, 50, "Furniture"),
            Product.Create("4K Monitor 27", "MON-4K-27", 549.99m, 75, "Electronics"),
            Product.Create("USB-C Hub 7-Port", "HUB-USBC-7", 49.99m, 300, "Electronics"),
            Product.Create("Standing Desk Mat", "MAT-STD-001", 59.99m, 150, "Furniture"),
            Product.Create("Noise-Cancelling Headphones", "HPH-NC-001", 249.99m, 120, "Electronics"),
            Product.Create("Webcam 1080p", "CAM-1080-001", 89.99m, 180, "Electronics"),
            Product.Create("LED Desk Lamp", "LMP-LED-001", 39.99m, 250, "Accessories"),
            Product.Create("Laptop Stand Aluminium", "STD-LAP-AL", 79.99m, 200, "Accessories"),
            Product.Create("Cable Management Kit", "CBL-MGT-001", 19.99m, 400, "Accessories"),
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
}
