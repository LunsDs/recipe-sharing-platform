namespace RecipeSharingPlatform.DTOs.Users;

public class AuthorSummaryDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
}