using Microsoft.EntityFrameworkCore;
using Task28Api.Data;
using Task28Api.Entities;

namespace Task28Api.Seed;

/// <summary>
/// Applies pending migrations and seeds an initial product catalog on application startup.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Migrates the database (relational providers only) and seeds sample products when none exist.
    /// </summary>
    /// <param name="services">The application's root service provider.</param>
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!context.Database.IsRelational())
            return;

        await context.Database.MigrateAsync();

        if (await context.Products.AnyAsync())
            return;

        var now = DateTime.UtcNow;
        var products = new[]
        {
            new Product { Name = "Wireless Mouse", Category = "Electronics", Price = 19.99m, CreatedAt = now },
            new Product { Name = "Mechanical Keyboard", Category = "Electronics", Price = 59.99m, CreatedAt = now },
            new Product { Name = "27-inch Monitor", Category = "Electronics", Price = 249.99m, CreatedAt = now },
            new Product { Name = "USB-C Hub", Category = "Electronics", Price = 34.50m, CreatedAt = now },
            new Product { Name = "Noise Cancelling Headphones", Category = "Electronics", Price = 199.00m, CreatedAt = now },
            new Product { Name = "Webcam 1080p", Category = "Electronics", Price = 45.00m, CreatedAt = now },
            new Product { Name = "Standing Desk", Category = "Furniture", Price = 349.99m, CreatedAt = now },
            new Product { Name = "Ergonomic Chair", Category = "Furniture", Price = 289.00m, CreatedAt = now },
            new Product { Name = "Bookshelf", Category = "Furniture", Price = 120.00m, CreatedAt = now },
            new Product { Name = "Filing Cabinet", Category = "Furniture", Price = 95.50m, CreatedAt = now },
            new Product { Name = "Desk Lamp", Category = "Furniture", Price = 29.99m, CreatedAt = now },
            new Product { Name = "Coffee Maker", Category = "Appliances", Price = 79.99m, CreatedAt = now },
            new Product { Name = "Blender", Category = "Appliances", Price = 49.99m, CreatedAt = now },
            new Product { Name = "Microwave Oven", Category = "Appliances", Price = 110.00m, CreatedAt = now },
            new Product { Name = "Air Fryer", Category = "Appliances", Price = 89.99m, CreatedAt = now },
            new Product { Name = "Vacuum Cleaner", Category = "Appliances", Price = 159.00m, CreatedAt = now },
            new Product { Name = "Novel: The Silent Sea", Category = "Books", Price = 14.99m, CreatedAt = now },
            new Product { Name = "Cookbook: Everyday Meals", Category = "Books", Price = 22.50m, CreatedAt = now },
            new Product { Name = "History of Rome", Category = "Books", Price = 18.75m, CreatedAt = now },
            new Product { Name = "Learn C# in Depth", Category = "Books", Price = 39.99m, CreatedAt = now },
            new Product { Name = "Running Shoes", Category = "Sportswear", Price = 74.99m, CreatedAt = now },
            new Product { Name = "Yoga Mat", Category = "Sportswear", Price = 24.99m, CreatedAt = now },
            new Product { Name = "Water Bottle", Category = "Sportswear", Price = 12.99m, CreatedAt = now },
            new Product { Name = "Gym Bag", Category = "Sportswear", Price = 34.99m, CreatedAt = now },
            new Product { Name = "Resistance Bands Set", Category = "Sportswear", Price = 19.99m, CreatedAt = now }
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}
