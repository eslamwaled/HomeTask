using Microsoft.EntityFrameworkCore;
using Task28Api.Data;

namespace Task28Api.Extensions;

/// <summary>
/// Registers the application's Entity Framework Core database context.
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// Adds <see cref="AppDbContext"/> configured against the "DefaultConnection" connection string.
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}
