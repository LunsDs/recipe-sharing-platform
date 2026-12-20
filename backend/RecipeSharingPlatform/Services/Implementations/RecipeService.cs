using Microsoft.EntityFrameworkCore;
using RecipeSharingPlatform.Data;
using RecipeSharingPlatform.DTOs.Recipes;
using RecipeSharingPlatform.DTOs.Users;
using RecipeSharingPlatform.Entities.Enums;
using RecipeSharingPlatform.Entities.Models;
using RecipeSharingPlatform.Services.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace RecipeSharingPlatform.Services.Implementations;

public class RecipeService : IRecipeService
{
    private readonly AppDbContext _DbContext;
    
    public RecipeService(AppDbContext dbContext) 
    {  
        _DbContext = dbContext; 
    }

    private static RecipeDto MapToDto(Recipe recipe)
    {
        return new RecipeDto
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            ImageUrl = recipe.ImageUrl,
            Category = recipe.Category,
            Difficulty = recipe.Difficulty,
            PrepTimeMinutes = recipe.PrepTimeMinutes,
            Servings = recipe.Servings,
            CreatedAt = recipe.CreatedAt,

            Author = new AuthorSummaryDto
            {
                Id = recipe.Author.Id,
                Username = recipe.Author.Username,
                AvatarUrl = recipe.Author.AvatarUrl
            },

            Ingredients = recipe.Ingredients.Select(i => new IngredientDto
            {
                Id = i.Id,
                Name = i.Name,
                Amount = i.Amount,
                Unit = i.Unit
            }).ToList(),

            Steps = recipe.Steps,
            IsFavorite = false
        };
    }
    public async Task<RecipeDto?> GetByIdAsync(Guid id)
    {
        var recipe = await _DbContext.Recipes
            .AsNoTracking()
            .Include(r => r.Author)
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == id);

        if(recipe == null)
        {
            return null;
        }

        return MapToDto(recipe);
    }
    public async Task<List<RecipeDto>> GetAllAsync(string? search,RecipeCategory? category,RecipeDifficulty? difficulty,string? sortBy,string? sortDir)
    {   
        // Nieskończone zapytanie sql, do którgo możemy dopisywać kolejne where.
        IQueryable<Recipe> query = _DbContext.Recipes
            .AsNoTracking()
            .Include(r => r.Author)
            .Include(r => r.Ingredients);

        if (category.HasValue)
        {
            query = query.Where(r => r.Category == category.Value);
        }

        if (difficulty.HasValue)
        {
            query = query.Where(r => r.Difficulty == difficulty.Value);
        }

        // Sprawdzamy czy użytkownik wybrał sorotwanie rosnące
        bool isAsc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);

        // Sprawdzamy po czym sortuje użytkownik, uwzgędniając też rodzaj sorotwania (malejący albo rosnacy)
        if (string.Equals(sortBy, "prepTimeMinutes", StringComparison.OrdinalIgnoreCase))
        {
            query = isAsc
                ? query.OrderBy(r => r.PrepTimeMinutes)
                : query.OrderByDescending(r => r.PrepTimeMinutes);
        }
        else
        {
            // Domyślnie sortujemy po dacie utworzenia (createdAt)
            query = isAsc
                ? query.OrderBy(r => r.CreatedAt)
                : query.OrderByDescending(r => r.CreatedAt);
        }

        // Zapytanie wysyłamy do SQL
        var recipes = await query.ToListAsync();

        // Sprawdzamy czy użytkownik wpisał jakikolwiek  tekst w wyszukiwarkę, jeżeli tak to sie wykona bo mamy negacje (!).
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Oczyszczamy tekst z białych znaków/spacji
            var term = search.Trim();

            // Sprawdzamy, czy wpisany w wyszukiwarkę tekst znajduje się w tytule przepisu lub w nazwie któregoś ze składników (bez patrzenia na wielkość liter)
            // Jeśli tak, tworzymy z pasujących przepisów nową listę
            recipes = recipes
                .Where(r =>
                    r.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    r.Ingredients.Any(i => i.Name.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        // Zamiana każdego przepisu z encji Recipe na RecipeDto
        return recipes.Select(r => MapToDto(r)).ToList();
    }

    }
