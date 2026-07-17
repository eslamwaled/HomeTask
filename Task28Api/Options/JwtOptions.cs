namespace Task28Api.Options;

/// <summary>
/// Strongly typed JWT signing and validation settings bound from the "JwtOptions" configuration section.
/// </summary>
public class JwtOptions
{
    /// <summary>
    /// The configuration section name this options class binds to.
    /// </summary>
    public const string SectionName = "JwtOptions";

    /// <summary>
    /// The token issuer ("iss" claim) that must be validated on incoming tokens.
    /// </summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// The token audience ("aud" claim) that must be validated on incoming tokens.
    /// </summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// The symmetric signing key used to sign and validate access tokens. Must be at least 32 characters.
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// The number of minutes an issued access token remains valid.
    /// </summary>
    public int ExpiryMinutes { get; set; }
}
