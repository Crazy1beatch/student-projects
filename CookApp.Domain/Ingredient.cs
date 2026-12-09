namespace CookApp.Domain;

/// <summary>Ингредиент каталога продуктов.</summary>
public sealed class Ingredient : Entity<int>
{
    public string Name { get; private set; } = string.Empty;
    public int WeightScore { get; private set; }
    public bool IsBasic { get; private set; }

    private Ingredient() { }

    public Ingredient(string name, int weightScore, bool isBasic = false)
    {
        SetName(name);
        SetWeight(weightScore);
        WeightScore = weightScore;
        IsBasic = isBasic;

        if (isBasic && weightScore != 0)
            throw new ArgumentException("Базовый ингредиент должен иметь вес 0 согласно разделу 2.3 ТЗ.", nameof(weightScore));
    }

    public void Rename(string name) => SetName(name);

    public void ChangeWeight(int weightScore)
    {
        SetWeight(weightScore);
        if (IsBasic && weightScore != 0)
            throw new ArgumentException("Вес базового ингредиента должен оставаться равным 0.", nameof(weightScore));
        WeightScore = weightScore;
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название ингредиента не может быть пустым.", nameof(name));

        var normalized = name.Trim();
        if (normalized.Length > 100)
            throw new ArgumentException("Название ингредиента не должно превышать 100 символов.", nameof(name));

        Name = normalized;
    }

    private static void SetWeight(int weightScore)
    {
        if (weightScore is < 0 or > 10)
            throw new ArgumentOutOfRangeException(nameof(weightScore), "Вес ингредиента должен быть от 0 до 10.");
    }
}
