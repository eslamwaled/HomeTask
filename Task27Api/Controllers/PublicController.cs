using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Task27Api.Controllers;

[Route("api/public")]
public class PublicController : ApiControllerBase
{
    [AllowAnonymous]
    [HttpGet("info")]
    public IActionResult Info()
        => Ok(new { message = "Public info reachable with a valid API key." });
}
