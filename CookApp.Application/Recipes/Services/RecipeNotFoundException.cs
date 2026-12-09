namespace CookApp.Application.Recipes.Services;

public sealed class RecipeNotFoundException : Exception
{
    public int RecipeId { get; }

    public RecipeNotFoundException(int recipeId)
        : base($"Рецепт с идентификатором {recipeId} не найден.")
    {
        RecipeId = recipeId;
    }
}
