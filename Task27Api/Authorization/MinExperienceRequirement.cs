using Microsoft.AspNetCore.Authorization;

namespace Task27Api.Authorization;

public class MinExperienceRequirement : IAuthorizationRequirement
{
    public int Years { get; }

    public MinExperienceRequirement(int years)
    {
        Years = years;
    }
}
