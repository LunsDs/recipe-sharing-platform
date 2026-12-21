using RecipeSharingPlatform.DTOs.Users;
using RecipeSharingPlatform.Entities.Enums;

namespace RecipeSharingPlatform.DTOs.Recipes;

public class RecipeDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public RecipeCategory Category { get; set; }
    public RecipeDifficulty Difficulty { get; set; }
    public int PrepTimeMinutes { get; set; }
    public int Servings { get; set; }
    public DateTime CreatedAt { get; set; }
    public required AuthorSummaryDto Author { get; set; }
    public List<IngredientDto> Ingredients { get; set; } = new();
    public List<string> Steps { get; set; } = new();
    public bool IsFavorite { get; set; }
}