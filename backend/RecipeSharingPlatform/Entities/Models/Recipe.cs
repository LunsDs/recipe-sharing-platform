using RecipeSharingPlatform.Entities.Enums;

namespace RecipeSharingPlatform.Entities.Models;

public class Recipe
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid AuthorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public RecipeCategory Category { get; set; }
    public RecipeDifficulty Difficulty { get; set; }
    public int PrepTimeMinutes { get; set; }
    public int Servings { get; set; }
    public List<string> Steps { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User Author { get; set; } = null!;
    public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<FavoriteRecipe> FavoritedBy { get; set; } = new List<FavoriteRecipe>();
}