using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Task27Api.Controllers;

[Authorize(Policy = "PremiumFeature")]
[Route("api/premium")]
public class PremiumController : ApiControllerBase
{
    [HttpGet]
    public IActionResult Get()
        => Ok(new { message = "Premium content unlocked." });
}
