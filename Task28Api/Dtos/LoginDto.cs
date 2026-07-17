using System.ComponentModel.DataAnnotations;

namespace Task28Api.Dtos;

/// <summary>
/// The credentials required to authenticate an existing user.
/// </summary>
public class LoginDto
{
    /// <summary>
    /// The account's registered email address.
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The account password.
    /// </summary>
    [Required]
    public string Password { get; set; } = string.Empty;
}
