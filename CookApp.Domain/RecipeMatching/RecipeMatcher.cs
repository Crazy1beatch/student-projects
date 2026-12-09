namespace CookApp.Domain.RecipeMatching;

/// <summary>Рассчитывает процент совпадения продуктов по формуле из ТЗ.</summary>
public sealed class RecipeMatcher
{
    public IReadOnlyList<RecipeMatchResult> Match(
        IEnumerable<Recipe> recipes,
        IEnumerable<Ingredient> catalog,
        IEnumerable<int> availableIngredientIds)
    {
        ArgumentNullException.ThrowIfNull(recipes);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(availableIngredientIds);

        var ingredientsById = catalog.ToDictionary(x => x.Id);
        var availableIds = availableIngredientIds.ToHashSet();
        // Базовые продукты (соль, перец, вода и масло) всегда есть у пользователя.
        availableIds.UnionWith(ingredientsById.Values.Where(x => x.IsBasic).Select(x => x.Id));

        return recipes
            .Select(recipe => Calculate(recipe, ingredientsById, availableIds))
            .OrderByDescending(result => result.Score)
            .ThenBy(result => result.Recipe.TimeMinutes)
            .ThenBy(result => result.Recipe.Name)
            .ToArray();
    }

    private static RecipeMatchResult Calculate(
        Recipe recipe,
        IReadOnlyDictionary<int, Ingredient> ingredientsById,
        IReadOnlySet<int> availableIds)
    {
        var recipeIngredients = recipe.RecipeIngredients;
        var totalWeight = 0;
        var missingWeight = 0;
        var missing = new List<Ingredient>();

        foreach (var recipeIngredient in recipeIngredients)
        {
            if (!ingredientsById.TryGetValue(recipeIngredient.IngredientId, out var ingredient))
                continue;

            totalWeight += ingredient.WeightScore;
            if (availableIds.Contains(ingredient.Id))
                continue;

            missing.Add(ingredient);
            missingWeight += ingredient.WeightScore;
        }

        // Если все ингредиенты базовые и их суммарный вес равен нулю,
        // деление на ноль не выполняем: такой рецепт полностью доступен.
        var score = totalWeight == 0
            ? 100m
            : Math.Clamp((1m - (decimal)missingWeight / totalWeight) * 100m, 0m, 100m);

        return new RecipeMatchResult(recipe, decimal.Round(score, 2), missing.OrderBy(x => x.Name).ToArray());
    }
}
