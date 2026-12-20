namespace RecipeSharingPlatform.Entities.Models;

public class Comment
{
    public int Id { get; set; }
    public Guid RecipeId { get; set; }
    public Guid AuthorId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje 
    public Recipe Recipe { get; set; } = null!;
    public User Author { get; set; } = null!;
}