using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Task28Api.Data;
using Task28Api.Entities;

namespace Task28Api.Tests;

/// <summary>
/// A <see cref="WebApplicationFactory{TEntryPoint}"/> that swaps the SQL Server
/// <see cref="AppDbContext"/> registration for an isolated, pre-seeded EF Core InMemory database.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"Task28Tests-{Guid.NewGuid()}";

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll(typeof(IDbContextOptionsConfiguration<AppDbContext>));

            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_databaseName));

            using var scope = services.BuildServiceProvider().CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.EnsureCreated();
            SeedProducts(context);
        });
    }

    private static void SeedProducts(AppDbContext context)
    {
        if (context.Products.Any())
            return;

        context.Products.AddRange(
            new Product { Name = "Integration Test Widget", Category = "Testing", Price = 9.99m, CreatedAt = DateTime.UtcNow },
            new Product { Name = "Integration Test Gadget", Category = "Testing", Price = 19.99m, CreatedAt = DateTime.UtcNow },
            new Product { Name = "Integration Test Gizmo", Category = "Electronics", Price = 29.99m, CreatedAt = DateTime.UtcNow });

        context.SaveChanges();
    }
}
