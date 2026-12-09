using CookApp.Domain;

namespace CookApp.Domain.Tests.Domain;

public sealed class RecipeTests
{
    [Fact]
    public void Constructor_TrimsRequiredFields()
    {
        var recipe = new Recipe("  Борщ  ", 90, "  Первое  ", "  Горячее  ", false);

        Assert.Equal("Борщ", recipe.Name);
        Assert.Equal(90, recipe.TimeMinutes);
        Assert.Equal("Первое", recipe.Course);
        Assert.Equal("Горячее", recipe.Type);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1441)]
    public void Constructor_WithInvalidCookingTime_ThrowsArgumentOutOfRangeException(int minutes)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Recipe("Борщ", minutes, "Первое", "Горячее", false));
    }

    [Fact]
    public void SetRecipeIngredients_RejectsEmptyCollection()
    {
        var recipe = new Recipe("Борщ", 90, "Первое", "Горячее", false);

        Assert.Throws<ArgumentException>(() => recipe.SetRecipeIngredients([]));
    }

    [Fact]
    public void SetRecipeIngredients_RejectsDuplicateIngredientIds()
    {
        var recipe = new Recipe("Борщ", 90, "Первое", "Горячее", false);
        var ingredients = new[]
        {
            new RecipeIngredient(1, 1, "шт."),
            new RecipeIngredient(1, 2, "шт.")
        };

        Assert.Throws<ArgumentException>(() => recipe.SetRecipeIngredients(ingredients));
    }

    [Fact]
    public void SetRecipeIngredients_ReplacesExistingCollection()
    {
        var recipe = new Recipe("Борщ", 90, "Первое", "Горячее", false);
        recipe.SetRecipeIngredients([new RecipeIngredient(1, 1, "шт.")]);

        recipe.SetRecipeIngredients([new RecipeIngredient(2, 2, "кг")]);

        var ingredient = Assert.Single(recipe.RecipeIngredients);
        Assert.Equal(2, ingredient.IngredientId);
        Assert.Equal(2, ingredient.Amount);
        Assert.Equal("кг", ingredient.Unit);
    }
}
