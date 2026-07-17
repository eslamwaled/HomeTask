using Task28Api.Common;
using Task28Api.Dtos;

namespace Task28Api.Services;

/// <summary>
/// Handles user registration and authentication.
/// </summary>
public interface IAuthService
{
    /// <summary>Registers a new user account and issues an access token.</summary>
    /// <returns>A conflict result if the email is already registered.</returns>
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto);

    /// <summary>Authenticates an existing user and issues an access token.</summary>
    /// <returns>An unauthorized result if the credentials are invalid.</returns>
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
}
