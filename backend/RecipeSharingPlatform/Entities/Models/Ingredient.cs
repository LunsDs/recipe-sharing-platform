namespace RecipeSharingPlatform.Entities.Models;

public class Ingredient
{
    public int Id { get; set; }
    public Guid RecipeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Amount { get; set; }
    public string Unit { get; set; } = string.Empty;

    // Relacje
    public Recipe Recipe { get; set; } = null!;
}