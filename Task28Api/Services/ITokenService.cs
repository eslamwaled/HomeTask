using Task28Api.Entities;

namespace Task28Api.Services;

/// <summary>
/// Issues signed JWT access tokens for authenticated users.
/// </summary>
public interface ITokenService
{
    /// <summary>Generates a signed JWT access token containing the user's claims.</summary>
    string GenerateAccessToken(User user);
}
