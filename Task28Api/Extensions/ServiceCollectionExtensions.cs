using Microsoft.AspNetCore.Identity;
using Task28Api.Entities;
using Task28Api.Mapping;
using Task28Api.Options;
using Task28Api.Repositories;
using Task28Api.Services;

namespace Task28Api.Extensions;

/// <summary>
/// Composition root: registers all application services, wiring configuration, infrastructure,
/// and the repository/service dependency graph.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers every service required by the application.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddDatabase(configuration);
        services.AddJwtAuthentication(configuration);
        services.AddApplicationVersioning();
        services.AddSwaggerDocumentation();
        services.AddResponseCaching();

        services.AddAutoMapper(typeof(MappingProfile));

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();

        services.AddControllers();

        return services;
    }
}
