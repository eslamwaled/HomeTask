using Microsoft.AspNetCore.Authorization;
using Task27Api.Authorization;

namespace Task27Api.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddApplicationAuthorization(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationHandler, MinExperienceHandler>();
        services.AddSingleton<IAuthorizationHandler, ProfileOwnerHandler>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy("CanDeleteUsers", policy => policy.RequireRole("Admin"));
            options.AddPolicy("CanViewReports", policy => policy.RequireRole("Admin", "Manager"));
            options.AddPolicy("PremiumFeature", policy => policy.RequireClaim("subscription", "premium"));
            options.AddPolicy("MinExperience", policy => policy.Requirements.Add(new MinExperienceRequirement(3)));
            options.AddPolicy("CanEditProfile", policy => policy.Requirements.Add(new ProfileOwnerRequirement()));
        });

        return services;
    }
}
