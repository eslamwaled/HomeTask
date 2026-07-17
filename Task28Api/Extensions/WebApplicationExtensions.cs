using Asp.Versioning.ApiExplorer;
using Task28Api.Seed;

namespace Task28Api.Extensions;

/// <summary>
/// Configures the ASP.NET Core HTTP request pipeline.
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// Applies migrations/seed data, then wires up Swagger (Development only), HTTPS redirection,
    /// response caching, authentication, authorization, and controller endpoints.
    /// </summary>
    public static WebApplication UseApplicationPipeline(this WebApplication app)
    {
        DatabaseSeeder.SeedAsync(app.Services).GetAwaiter().GetResult();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
                foreach (var description in provider.ApiVersionDescriptions.OrderByDescending(d => d.ApiVersion))
                {
                    options.SwaggerEndpoint(
                        $"/swagger/{description.GroupName}/swagger.json",
                        description.GroupName.ToUpperInvariant());
                }
            });
        }

        app.UseHttpsRedirection();

        app.UseResponseCaching();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}
