namespace Task27Api.Dtos;

public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int YearsExperience { get; set; }
    public string Subscription { get; set; } = string.Empty;
}
