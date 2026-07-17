using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Task27Api.Entities;

namespace Task27Api.Authorization;

public class ProfileOwnerHandler : AuthorizationHandler<ProfileOwnerRequirement, User>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ProfileOwnerRequirement requirement,
        User resource)
    {
        var subject = context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (subject == resource.Id.ToString() || context.User.IsInRole("Admin"))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
