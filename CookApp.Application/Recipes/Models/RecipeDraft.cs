namespace CookApp.Application.Recipes.Models;

/// <summary>Данные для создания или полного обновления рецепта.</summary>
public sealed record RecipeDraft(
    string Name,
    int TimeMinutes,
    string Course,
    string Type,
    bool Iterative,
    string Description,
    IReadOnlyCollection<RecipeIngredientDraft> Ingredients,
    IReadOnlyCollection<RecipeStepDraft> Steps,
    IReadOnlyCollection<string>? Photos = null,
    IReadOnlyCollection<string>? Links = null);

public sealed record RecipeIngredientDraft(int IngredientId, decimal Amount, string Unit);

/// <param name="TimerMinutes">Длительность таймера в минутах; null — таймер не нужен.</param>
public sealed record RecipeStepDraft(string Text, int? TimerMinutes = null);
