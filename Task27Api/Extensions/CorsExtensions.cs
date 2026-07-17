namespace Task27Api.Extensions;

public static class CorsExtensions
{
    public const string AllowAllPolicy = "AllowAll";
    public const string ProductionPolicy = "Production";

    public static IServiceCollection AddApplicationCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(AllowAllPolicy, policy => policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod());

            options.AddPolicy(ProductionPolicy, policy => policy
                .WithOrigins(allowedOrigins)
                .WithHeaders("Authorization", "Content-Type", "X-Api-Key")
                .WithMethods("GET", "POST", "PUT", "DELETE"));
        });

        return services;
    }
}
