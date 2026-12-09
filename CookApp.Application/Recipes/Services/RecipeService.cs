using CookApp.Application.Recipes.Abstractions;
using CookApp.Application.Recipes.Models;
using CookApp.Domain;
using CookApp.Domain.Recipes_Data;
using CookApp.Domain.RecipeMatching;

namespace CookApp.Application.Recipes.Services;

/// <summary>
/// Реализует пользовательские сценарии работы с рецептами.
/// Здесь находятся проверки сценариев и сборка доменной модели, но нет EF Core и Razor Pages.
/// </summary>
public sealed class RecipeService : IRecipeService
{
    private readonly IRecipeRepository recipes;
    private readonly IIngredientRepository ingredients;

    public RecipeService(IRecipeRepository recipes, IIngredientRepository ingredients)
    {
        this.recipes = recipes ?? throw new ArgumentNullException(nameof(recipes));
        this.ingredients = ingredients ?? throw new ArgumentNullException(nameof(ingredients));
    }

    public Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken cancellationToken = default) =>
        recipes.GetAllAsync(cancellationToken);

    public Task<IReadOnlyList<Ingredient>> GetIngredientsAsync(CancellationToken cancellationToken = default) =>
        ingredients.GetAllAsync(cancellationToken);

    public async Task<IReadOnlyList<RecipeMatchItem>> MatchRecipesAsync(
        IEnumerable<int> availableIngredientIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(availableIngredientIds);
        var selectedIds = availableIngredientIds.Distinct().ToArray();
        if (selectedIds.Any(id => id <= 0))
            throw new ArgumentException("Идентификаторы ингредиентов должны быть положительными.", nameof(availableIngredientIds));

        var catalog = await ingredients.GetAllAsync(cancellationToken);
        var knownIds = catalog.Select(x => x.Id).ToHashSet();
        if (selectedIds.Any(id => !knownIds.Contains(id)))
            throw new ArgumentException("Выбранный ингредиент отсутствует в каталоге.", nameof(availableIngredientIds));

        var matcher = new RecipeMatcher();
        return matcher.Match(await recipes.GetAllAsync(cancellationToken), catalog, selectedIds)
            .Select(x => new RecipeMatchItem(x.Recipe, x.Score, x.MissingIngredients))
            .ToArray();
    }

    public async Task<Recipe> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        ValidateId(id);
        return await recipes.GetByIdAsync(id, cancellationToken)
            ?? throw new RecipeNotFoundException(id);
    }

    public Task<IReadOnlyDictionary<int, string>> GetIngredientNamesAsync(
        IEnumerable<int> ingredientIds,
        CancellationToken cancellationToken = default) =>
        ingredients.GetNamesByIdsAsync(ingredientIds, cancellationToken);

    public async Task<Recipe> CreateAsync(RecipeDraft draft, CancellationToken cancellationToken = default)
    {
        ValidateDraft(draft);
        await EnsureIngredientsExistAsync(draft.Ingredients, cancellationToken);

        var recipe = new Recipe(draft.Name, draft.TimeMinutes, draft.Course, draft.Type, draft.Iterative);
        recipe.SetRecipeIngredients(BuildIngredients(draft.Ingredients));
        recipe.SetData(BuildRecipeData(draft));

        await recipes.AddAsync(recipe, cancellationToken);
        await recipes.SaveChangesAsync(cancellationToken);
        return recipe;
    }

    public async Task<Recipe> UpdateAsync(int id, RecipeDraft draft, CancellationToken cancellationToken = default)
    {
        ValidateId(id);
        ValidateDraft(draft);

        var recipe = await recipes.GetByIdAsync(id, cancellationToken)
            ?? throw new RecipeNotFoundException(id);

        await EnsureIngredientsExistAsync(draft.Ingredients, cancellationToken);

        recipe.UpdateDetails(draft.Name, draft.TimeMinutes, draft.Course, draft.Type, draft.Iterative);
        recipe.SetRecipeIngredients(BuildIngredients(draft.Ingredients));
        UpdateRecipeData(recipe, draft);

        await recipes.SaveChangesAsync(cancellationToken);
        return recipe;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        ValidateId(id);
        var recipe = await recipes.GetByIdAsync(id, cancellationToken)
            ?? throw new RecipeNotFoundException(id);

        recipes.Remove(recipe);
        await recipes.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureIngredientsExistAsync(
        IReadOnlyCollection<RecipeIngredientDraft> recipeIngredients,
        CancellationToken cancellationToken)
    {
        var requestedIds = recipeIngredients.Select(x => x.IngredientId).Distinct().ToArray();
        var existingIds = await ingredients.GetExistingIdsAsync(requestedIds, cancellationToken);
        var missingIds = requestedIds.Where(id => !existingIds.Contains(id)).ToArray();
        if (missingIds.Length > 0)
            throw new IngredientNotFoundException(missingIds);
    }

    private static IReadOnlyCollection<RecipeIngredient> BuildIngredients(
        IEnumerable<RecipeIngredientDraft> source) =>
        source.Select(x => new RecipeIngredient(x.IngredientId, x.Amount, x.Unit)).ToArray();

    private static RecipeData BuildRecipeData(RecipeDraft draft) => RecipeMaker.Create(
        draft.Description,
        BuildSteps(draft.Steps),
        (draft.Photos ?? Array.Empty<string>()).Select(x => new Photo(x)).ToList(),
        (draft.Links ?? Array.Empty<string>()).Select(x => new Link(x)).ToList());

    private static void UpdateRecipeData(Recipe recipe, RecipeDraft draft)
    {
        var steps = BuildSteps(draft.Steps);
        var photos = (draft.Photos ?? Array.Empty<string>()).Select(x => new Photo(x)).ToArray();
        var links = (draft.Links ?? Array.Empty<string>()).Select(x => new Link(x)).ToArray();

        if (recipe.Data is null)
        {
            recipe.SetData(RecipeMaker.Create(draft.Description, steps, photos, links));
            return;
        }

        recipe.Data.UpdateText(new RecipeText(draft.Description));
        recipe.Data.ReplaceSteps(steps);
        recipe.Data.ReplacePhotos(photos);
        recipe.Data.ReplaceLinks(links);
    }

    private static IReadOnlyList<RecipeStep> BuildSteps(IEnumerable<RecipeStepDraft> source) =>
        source.Select((step, index) => new RecipeStep(
            step.Text,
            step.TimerMinutes.HasValue ? StepTimer.FromMinutes(step.TimerMinutes.Value) : null,
            index + 1)).ToArray();

    private static void ValidateDraft(RecipeDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(draft.Ingredients);
        ArgumentNullException.ThrowIfNull(draft.Steps);
        if (draft.Ingredients.Count == 0)
            throw new ArgumentException("Добавьте хотя бы один ингредиент.", nameof(draft));
        if (draft.Steps.Count == 0)
            throw new ArgumentException("Добавьте хотя бы один шаг приготовления.", nameof(draft));
        if (draft.Ingredients.Any(x => x is null))
            throw new ArgumentException("Состав рецепта содержит пустой элемент.", nameof(draft));
        if (draft.Steps.Any(x => x is null))
            throw new ArgumentException("Список шагов содержит пустой элемент.", nameof(draft));
        if (draft.Ingredients.Select(x => x.IngredientId).Distinct().Count() != draft.Ingredients.Count)
            throw new ArgumentException("Один ингредиент нельзя указывать несколько раз.", nameof(draft));
        if (draft.Steps.Any(x => x.TimerMinutes is <= 0))
            throw new ArgumentException("Длительность таймера должна быть больше нуля.", nameof(draft));
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Идентификатор рецепта должен быть положительным.");
    }
}
