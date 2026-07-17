using Microsoft.AspNetCore.Authorization;

namespace Task27Api.Authorization;

public class MinExperienceHandler : AuthorizationHandler<MinExperienceRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinExperienceRequirement requirement)
    {
        var yearsClaim = context.User.FindFirst("yearsExperience")?.Value;

        if (int.TryParse(yearsClaim, out var years) && years >= requirement.Years)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
