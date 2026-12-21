using RecipeSharingPlatform.DTOs.Recipes;
using RecipeSharingPlatform.Entities.Enums;

namespace RecipeSharingPlatform.Services.Interfaces;

public interface IRecipeService
{
    // Metoda zwaracają liste przepisów w JSON-ie dla podanych paramtrów wyszukiwania i filtrów
    // search - tekst wpisany w wyszukiwarke
    // category - wybrana kategoria
    // difficulty - wybrana trudność
    // sortBy - po czym sortuje (createdAt lub prepTimeMinutes)
    // sortDir - kierunek sortowania (asc - rosnąco lub desc malejąco)
    Task<List<RecipeDto>> GetAllAsync(
        string? search, 
        RecipeCategory? category, 
        RecipeDifficulty? difficulty, 
        string? sortBy, 
        string? sortDir);

    // metoda obsługująca klikniecie w konkretny przepis 
    Task<RecipeDto?> GetByIdAsync(Guid id);
}
