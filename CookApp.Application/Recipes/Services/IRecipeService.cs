using CookApp.Application.Recipes.Models;
using CookApp.Domain;

namespace CookApp.Application.Recipes.Services;

/// <summary>Сценарии приложения для работы с рецептами.</summary>
public interface IRecipeService
{
    Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ingredient>> GetIngredientsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RecipeMatchItem>> MatchRecipesAsync(
        IEnumerable<int> availableIngredientIds,
        CancellationToken cancellationToken = default);
    Task<Recipe> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<int, string>> GetIngredientNamesAsync(
        IEnumerable<int> ingredientIds,
        CancellationToken cancellationToken = default);
    Task<Recipe> CreateAsync(RecipeDraft draft, CancellationToken cancellationToken = default);
    Task<Recipe> UpdateAsync(int id, RecipeDraft draft, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
