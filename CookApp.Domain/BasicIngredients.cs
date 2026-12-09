namespace CookApp.Domain;

/// <summary>Ингредиенты, которые по ТЗ всегда считаются имеющимися у пользователя.</summary>
public static class BasicIngredients
{
    public const int WeightScore = 0;

    public static IReadOnlyList<string> Names { get; } = Array.AsReadOnly(new[]
    {
        "Соль",
        "Перец черный",
        "Вода",
        "Растительное масло"
    });

    public static bool IsBasicName(string name) =>
        Names.Contains(name?.Trim() ?? string.Empty, StringComparer.OrdinalIgnoreCase);
}
