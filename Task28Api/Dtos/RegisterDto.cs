using System.ComponentModel.DataAnnotations;

namespace Task28Api.Dtos;

/// <summary>
/// The payload required to register a new user.
/// </summary>
public class RegisterDto
{
    /// <summary>
    /// The email address to register the account under.
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The display name for the new account.
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// The account password.
    /// </summary>
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
}
