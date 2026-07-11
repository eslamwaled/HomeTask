using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task26Api.Dtos;

namespace Task26Api.Controllers;

[Route("api/profile")]
public class ProfileController : ApiControllerBase
{
    [Authorize]
    [HttpGet]
    public IActionResult Get()
    {
        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(subject, out var userId))
            return Unauthorized();

        var profile = new ProfileDto
        {
            UserId = userId,
            Email = User.FindFirstValue(JwtRegisteredClaimNames.Email)
                ?? User.FindFirstValue(ClaimTypes.Email)
                ?? string.Empty,
            UserName = User.FindFirstValue(JwtRegisteredClaimNames.Name)
                ?? User.FindFirstValue(ClaimTypes.Name)
                ?? string.Empty
        };

        return Ok(profile);
    }
}
