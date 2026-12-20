namespace RecipeSharingPlatform.Entities.Models;

public class FavoriteRecipe
{
    public Guid UserId { get; set; }
    public Guid RecipeId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje 
    public User User { get; set; } = null!;
    public Recipe Recipe { get; set; } = null!;
}