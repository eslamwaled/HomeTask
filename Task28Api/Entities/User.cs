namespace Task28Api.Entities;

/// <summary>
/// A registered application user.
/// </summary>
public class User
{
    /// <summary>
    /// The unique identifier of the user.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The user's unique email address, used as the login identifier.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The user's display name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// The salted hash of the user's password.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;
}
