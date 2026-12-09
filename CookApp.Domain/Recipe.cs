using CookApp.Domain.Recipes_Data;

namespace CookApp.Domain;

/// <summary>Рецепт с нормализованным составом ингредиентов.</summary>
public class Recipe : Entity<int>
{
    public string Name { get; private set; } = string.Empty;

    public int TimeMinutes { get; private set; }
    public string Course { get; private set; } = string.Empty;
    public string Type { get; private set; } = string.Empty;
    public bool Iterative { get; private set; }

    public RecipeId? DataId { get; private set; }
    public RecipeData? Data { get; private set; }

    private readonly List<RecipeIngredient> recipeIngredients = new();
    public IReadOnlyCollection<RecipeIngredient> RecipeIngredients => recipeIngredients.AsReadOnly();

    private Recipe() { }

    public Recipe(string name, int timeMinutes, string course, string type, bool iterative)
    {
        SetName(name);
        SetTime(timeMinutes);
        Course = NormalizeRequiredText(course, nameof(course), 60);
        Type = NormalizeRequiredText(type, nameof(type), 60);
        Iterative = iterative;
    }

    public void UpdateDetails(string name, int timeMinutes, string course, string type, bool iterative)
    {
        SetName(name);
        SetTime(timeMinutes);
        Course = NormalizeRequiredText(course, nameof(course), 60);
        Type = NormalizeRequiredText(type, nameof(type), 60);
        Iterative = iterative;
    }

    public void SetData(RecipeData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        Data = data;
        DataId = data.Id;
    }

    public void SetRecipeIngredients(IEnumerable<RecipeIngredient> ingredients)
    {
        ArgumentNullException.ThrowIfNull(ingredients);
        var replacement = ingredients.ToList();
        if (replacement.Count == 0)
            throw new ArgumentException("В рецепте должен быть хотя бы один ингредиент.", nameof(ingredients));
        if (replacement.Any(x => x is null))
            throw new ArgumentException("Состав рецепта не может содержать пустые элементы.", nameof(ingredients));
        if (replacement.Select(x => x.IngredientId).Distinct().Count() != replacement.Count)
            throw new ArgumentException("Один ингредиент нельзя добавлять в рецепт несколько раз.", nameof(ingredients));

        recipeIngredients.Clear();
        recipeIngredients.AddRange(replacement);
    }

    private void SetName(string name) => Name = NormalizeRequiredText(name, nameof(name), 150);

    private void SetTime(int timeMinutes)
    {
        if (timeMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(timeMinutes), "Время приготовления должно быть больше нуля.");
        if (timeMinutes > 24 * 60)
            throw new ArgumentOutOfRangeException(nameof(timeMinutes), "Время приготовления не должно превышать 24 часа.");
        TimeMinutes = timeMinutes;
    }

    private static string NormalizeRequiredText(string value, string parameterName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Значение не может быть пустым.", parameterName);

        var normalized = value.Trim();
        if (normalized.Length > maxLength)
            throw new ArgumentException($"Длина значения не должна превышать {maxLength} символов.", parameterName);

        return normalized;
    }


}
