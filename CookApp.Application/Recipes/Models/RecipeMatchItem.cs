namespace CookApp.Application.Recipes.Models;

/// <summary>Данные для отображения результата подбора.</summary>
public sealed record RecipeMatchItem(
    CookApp.Domain.Recipe Recipe,
    decimal Score,
    IReadOnlyList<CookApp.Domain.Ingredient> MissingIngredients);
