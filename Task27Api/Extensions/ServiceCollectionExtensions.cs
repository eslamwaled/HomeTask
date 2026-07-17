using Microsoft.AspNetCore.Identity;
using Task27Api.Entities;
using Task27Api.Mapping;
using Task27Api.Options;
using Task27Api.Repositories;
using Task27Api.Services;

namespace Task27Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddDatabase(configuration);
        services.AddJwtAuthentication(configuration);
        services.AddApplicationAuthorization();
        services.AddApplicationCors(configuration);
        services.AddApplicationRateLimiting();
        services.AddSwaggerDocumentation();

        services.AddAutoMapper(typeof(MappingProfile));

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();

        services.AddControllers();

        return services;
    }
}
