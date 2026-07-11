using Microsoft.AspNetCore.Identity;
using Task26Api.Entities;
using Task26Api.Mapping;
using Task26Api.Options;
using Task26Api.Repositories;
using Task26Api.Services;

namespace Task26Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddDatabase(configuration);
        services.AddJwtAuthentication(configuration);
        services.AddSwaggerDocumentation();

        services.AddAutoMapper(typeof(MappingProfile));

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<IProductService, ProductService>();

        services.AddControllers();

        return services;
    }
}
