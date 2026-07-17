using Microsoft.AspNetCore.Mvc;
using Task28Api.Common;

namespace Task28Api.Controllers;

/// <summary>
/// Base controller that maps <see cref="Result"/>/<see cref="Result{T}"/> outcomes from the
/// service layer to the appropriate HTTP status codes.
/// </summary>
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Maps a valueless result to 200 OK or the appropriate error status.</summary>
    protected IActionResult FromResult(Result result)
        => result.IsSuccess ? Ok() : MapFailure(result);

    /// <summary>Maps a result to 200 OK with its value, or the appropriate error status.</summary>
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
