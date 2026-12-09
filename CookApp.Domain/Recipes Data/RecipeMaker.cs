namespace CookApp.Domain.Recipes_Data;

/// <summary>Фабрика для создания дополнительного содержимого рецепта.</summary>
public static class RecipeMaker
{
    /// <summary>Создаёт данные рецепта без фотографий и внешних ссылок.</summary>
    public static RecipeData Create(string text, IEnumerable<RecipeStep> steps) =>
        Create(text, steps, Array.Empty<Photo>(), Array.Empty<Link>());

    /// <summary>Создаёт данные рецепта со всеми дополнительными материалами.</summary>
    public static RecipeData Create(
        string text,
        IEnumerable<RecipeStep> steps,
        IEnumerable<Photo> photos,
        IEnumerable<Link> links)
    {
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(photos);
        ArgumentNullException.ThrowIfNull(links);

        return new RecipeData(
            RecipeId.New(),
            new RecipeText(text),
            photos.ToList(),
            links.ToList(),
            steps.ToList());
    }
}
