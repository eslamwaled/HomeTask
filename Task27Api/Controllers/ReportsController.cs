using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Task27Api.Controllers;

[Authorize]
[Route("api/reports")]
public class ReportsController : ApiControllerBase
{
    [Authorize(Policy = "CanViewReports")]
    [HttpGet]
    public IActionResult Get()
        => Ok(new { message = "Reports overview." });

    [Authorize(Policy = "MinExperience")]
    [HttpGet("advanced")]
    public IActionResult Advanced()
        => Ok(new { message = "Advanced reports." });
}
