using Task27Api.Middleware;
using Task27Api.Seed;

namespace Task27Api.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseApplicationPipeline(this WebApplication app)
    {
        DatabaseSeeder.SeedAsync(app.Services).GetAwaiter().GetResult();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseCors(app.Environment.IsDevelopment() ? CorsExtensions.AllowAllPolicy : CorsExtensions.ProductionPolicy);

        app.UseRateLimiter();

        app.UseApiKeyMiddleware();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }

    private static IApplicationBuilder UseApiKeyMiddleware(this IApplicationBuilder app)
        => app.UseMiddleware<ApiKeyMiddleware>();
}
