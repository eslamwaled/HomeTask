using Asp.Versioning;

namespace Task28Api.Extensions;

/// <summary>
/// Configures URL-segment based API versioning.
/// </summary>
public static class VersioningExtensions
{
    /// <summary>
    /// Adds API versioning with URL segment versioning (e.g. <c>api/v1/products</c>), a default
    /// version of 1.0, and version reporting via the <c>api-supported-versions</c> response header.
    /// </summary>
    public static IServiceCollection AddApplicationVersioning(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

        return services;
    }
}
