using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecipeSharingPlatform.DTOs.Recipes;
using RecipeSharingPlatform.Entities.Enums;
using RecipeSharingPlatform.Services.Interfaces;

namespace RecipeSharingPlatform.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class RecipesController : ControllerBase
{
    private readonly IRecipeService _recipeService;
    public RecipesController(IRecipeService recipeService)
    {
        _recipeService = recipeService;
    }

    // GET /api/v1/recipes?search=...&category=...&difficulty=...&sortBy=...&sortDir=...
    [HttpGet]
    public async Task<ActionResult<List<RecipeDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] RecipeCategory? category,
        [FromQuery] RecipeDifficulty? difficulty,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortDir)
    {
        var recipes = await _recipeService.GetAllAsync(search, category, difficulty, sortBy, sortDir);
        return Ok(recipes);
    }
    // GET /api/v1/recipes/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RecipeDto>> GetById([FromRoute] Guid id)
    {
        var recipe = await _recipeService.GetByIdAsync(id);
        if (recipe == null)
        {
            return NotFound(new { status = 404, message = "Nie znaleziono przepisu." });
        }
        return Ok(recipe);
    }
}
