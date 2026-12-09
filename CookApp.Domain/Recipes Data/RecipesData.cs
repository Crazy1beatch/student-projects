using System.Collections.Generic;

namespace CookApp.Domain.Recipes_Data;

/// <summary>Дополнительное содержимое рецепта: описание, фотографии, ссылки и шаги.</summary>
public class RecipeData : Entity<RecipeId>
{
    private List<Photo> photos = new();
    private List<Link> links = new();
    private List<RecipeStep> steps = new();

    public RecipeText Text { get; private set; } = null!;
    public IReadOnlyList<Photo> Photos => photos;
    public IReadOnlyList<Link> Links => links;
    public IReadOnlyList<RecipeStep> Steps => steps;

    private RecipeData() { }

    public RecipeData(RecipeId id, RecipeText text, List<Photo> photos,
        List<Link> links, List<RecipeStep> steps)
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException("Идентификатор данных рецепта не может быть пустым.", nameof(id));
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(photos);
        ArgumentNullException.ThrowIfNull(links);
        ArgumentNullException.ThrowIfNull(steps);
        if (photos.Any(photo => photo is null) || links.Any(link => link is null))
            throw new ArgumentException("Списки фотографий и ссылок не могут содержать пустые элементы.");

        if (steps.Count == 0)
            throw new ArgumentException("У рецепта должен быть хотя бы один шаг приготовления.", nameof(steps));
        if (steps.Any(step => step is null))
            throw new ArgumentException("Список шагов не может содержать пустые элементы.", nameof(steps));
        if (steps.Select(step => step.StepNumber).Distinct().Count() != steps.Count)
            throw new ArgumentException("Номера шагов должны быть уникальными.", nameof(steps));

        Id = id;
        Text = text;
        this.photos = new List<Photo>(photos);
        this.links = new List<Link>(links);
        this.steps = new List<RecipeStep>(steps);
    }

    public void UpdateText(RecipeText text)
    {
        ArgumentNullException.ThrowIfNull(text);
        Text = text;
    }

    public void ReplacePhotos(IEnumerable<Photo> newPhotos)
    {
        ArgumentNullException.ThrowIfNull(newPhotos);
        var replacement = newPhotos.ToList();
        if (replacement.Any(photo => photo is null))
            throw new ArgumentException("Список фотографий не может содержать пустые элементы.", nameof(newPhotos));
        photos = replacement;
    }

    public void ReplaceLinks(IEnumerable<Link> newLinks)
    {
        ArgumentNullException.ThrowIfNull(newLinks);
        var replacement = newLinks.ToList();
        if (replacement.Any(link => link is null))
            throw new ArgumentException("Список ссылок не может содержать пустые элементы.", nameof(newLinks));
        links = replacement;
    }

    public void ReplaceSteps(IEnumerable<RecipeStep> newSteps)
    {
        ArgumentNullException.ThrowIfNull(newSteps);
        var replacement = newSteps.ToList();
        if (replacement.Count == 0)
            throw new ArgumentException("У рецепта должен быть хотя бы один шаг приготовления.", nameof(newSteps));
        if (replacement.Any(step => step is null))
            throw new ArgumentException("Список шагов не может содержать пустые элементы.", nameof(newSteps));
        if (replacement.Select(step => step.StepNumber).Distinct().Count() != replacement.Count)
            throw new ArgumentException("Номера шагов должны быть уникальными.", nameof(newSteps));
        steps = replacement;
    }
}
