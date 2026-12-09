namespace CookApp.Domain;

/// <summary>Количество конкретного ингредиента, необходимое для рецепта.</summary>
public sealed record RecipeIngredient
{
    public int IngredientId { get; }
    public decimal Amount { get; }
    public string Unit { get; }

    public RecipeIngredient(int ingredientId, decimal amount, string unit)
    {
        if (ingredientId <= 0)
            throw new ArgumentOutOfRangeException(nameof(ingredientId), "Идентификатор ингредиента должен быть положительным.");
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество должно быть больше нуля.");
        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Единица измерения не может быть пустой.", nameof(unit));

        var normalizedUnit = unit.Trim();
        if (normalizedUnit.Length > 30)
            throw new ArgumentException("Единица измерения не должна превышать 30 символов.", nameof(unit));

        IngredientId = ingredientId;
        Amount = amount;
        Unit = normalizedUnit;
    }
}
