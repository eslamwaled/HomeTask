using Microsoft.AspNetCore.Mvc;
using Task27Api.Common;

namespace Task27Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResult(Result result)
        => result.IsSuccess ? Ok() : MapFailure(result);

    protected IActionResult FromResult<T>(Result<T> result)
        => result.IsSuccess ? Ok(result.Value) : MapFailure(result);

    private IActionResult MapFailure(Result result) => result.ErrorType switch
    {
        ErrorType.Unauthorized => Unauthorized(new { message = result.Error }),
        ErrorType.NotFound => NotFound(new { message = result.Error }),
        ErrorType.Conflict => Conflict(new { message = result.Error }),
        _ => BadRequest(new { message = result.Error })
    };
}
