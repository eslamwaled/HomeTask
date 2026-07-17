namespace Task27Api.Dtos;

public class UpdateProfileDto
{
    public string UserName { get; set; } = string.Empty;
    public int YearsExperience { get; set; }
    public string Subscription { get; set; } = string.Empty;
}
