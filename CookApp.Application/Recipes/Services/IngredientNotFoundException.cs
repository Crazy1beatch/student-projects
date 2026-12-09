namespace CookApp.Application.Recipes.Services;

public sealed class IngredientNotFoundException : Exception
{
    public IReadOnlyCollection<int> IngredientIds { get; }

    public IngredientNotFoundException(IEnumerable<int> ingredientIds)
        : this(ingredientIds.Distinct().Order().ToArray()) { }

    private IngredientNotFoundException(int[] ingredientIds)
        : base($"В каталоге не найдены ингредиенты: {string.Join(", ", ingredientIds)}.")
    {
        IngredientIds = ingredientIds;
    }
}
