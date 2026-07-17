namespace Task28Api.Dtos;

/// <summary>
/// The response returned after a successful registration or login.
/// </summary>
public class AuthResponseDto
{
    /// <summary>
    /// The authenticated user's identifier.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// The authenticated user's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The authenticated user's display name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// The signed JWT access token.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// The UTC instant at which the access token expires.
    /// </summary>
    public DateTime ExpiresAt { get; set; }
}
