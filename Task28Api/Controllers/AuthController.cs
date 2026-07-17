using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Task28Api.Dtos;
using Task28Api.Services;

namespace Task28Api.Controllers;

/// <summary>
/// Registration and login endpoints.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthController"/> class.
    /// </summary>
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new user account.
    /// </summary>
    /// <param name="dto">The registration details.</param>
    /// <returns>The issued access token for the newly created account.</returns>
    /// <response code="200">The account was created and an access token was issued.</response>
    /// <response code="400">The request body failed validation.</response>
    /// <response code="409">An account with the given email already exists.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterDto dto)
        => FromResult(await _authService.RegisterAsync(dto));

    /// <summary>
    /// Authenticates an existing user.
    /// </summary>
    /// <param name="dto">The login credentials.</param>
    /// <returns>The issued access token for the authenticated account.</returns>
    /// <response code="200">Authentication succeeded and an access token was issued.</response>
    /// <response code="400">The request body failed validation.</response>
    /// <response code="401">The email or password was incorrect.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginDto dto)
        => FromResult(await _authService.LoginAsync(dto));
}
