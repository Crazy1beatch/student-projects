namespace CookApp.Domain.RecipeMatching;

/// <summary>Результат сопоставления рецепта с продуктами пользователя.</summary>
public sealed record RecipeMatchResult(
    Recipe Recipe,
    decimal Score,
    IReadOnlyList<Ingredient> MissingIngredients);
