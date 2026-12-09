using CookApp.Domain;
using CookApp.Domain.RecipeMatching;

namespace CookApp.Domain.Tests.RecipeMatching;

public sealed class RecipeMatcherTests
{
    private readonly RecipeMatcher matcher = new();

    [Fact]
    public void Match_WhenAllWeightedIngredientsAreAvailable_Returns100Percent()
    {
        var potato = Ingredient(1, "Картофель", 2);
        var chicken = Ingredient(2, "Курица", 4);
        var recipe = Recipe("Курица с картофелем", 40, 1, 2);

        var result = Assert.Single(matcher.Match(
            [recipe], [potato, chicken], [1, 2]));

        Assert.Equal(100m, result.Score);
        Assert.Empty(result.MissingIngredients);
    }

    [Fact]
    public void Match_WhenSomeIngredientsAreMissing_UsesWeightedFormula()
    {
        var potato = Ingredient(1, "Картофель", 2);
        var chicken = Ingredient(2, "Курица", 4);
        var recipe = Recipe("Курица с картофелем", 40, 1, 2);

        var result = Assert.Single(matcher.Match(
            [recipe], [potato, chicken], [1]));

        // (1 - 4 / (2 + 4)) * 100 = 33.33%
        Assert.Equal(33.33m, result.Score);
        Assert.Collection(result.MissingIngredients,
            missing => Assert.Equal("Курица", missing.Name));
    }

    [Fact]
    public void Match_WhenBasicIngredientIsNotSelected_TreatsItAsAvailable()
    {
        var potato = Ingredient(1, "Картофель", 2);
        var salt = Ingredient(2, "Соль", 0, isBasic: true);
        var recipe = Recipe("Картофель с солью", 20, 1, 2);

        var result = Assert.Single(matcher.Match(
            [recipe], [potato, salt], [1]));

        Assert.Equal(100m, result.Score);
        Assert.Empty(result.MissingIngredients);
    }

    [Fact]
    public void Match_WhenRecipeContainsOnlyBasicIngredients_Returns100Percent()
    {
        var salt = Ingredient(1, "Соль", 0, isBasic: true);
        var water = Ingredient(2, "Вода", 0, isBasic: true);
        var recipe = Recipe("Солёная вода", 5, 1, 2);

        var result = Assert.Single(matcher.Match(
            [recipe], [salt, water], Array.Empty<int>()));

        Assert.Equal(100m, result.Score);
        Assert.Empty(result.MissingIngredients);
    }

    [Fact]
    public void Match_SortsByScoreThenCookingTimeThenName()
    {
        var available = Ingredient(1, "Картофель", 2);
        var missing = Ingredient(2, "Курица", 2);
        var full = Recipe("Полный рецепт", 60, 1);
        var partialSlow = Recipe("Медленный рецепт", 30, 1, 2);
        var partialFast = Recipe("Быстрый рецепт", 15, 1, 2);

        var results = matcher.Match(
            [partialSlow, full, partialFast],
            [available, missing],
            [1]);

        Assert.Collection(results,
            first =>
            {
                Assert.Equal("Полный рецепт", first.Recipe.Name);
                Assert.Equal(100m, first.Score);
            },
            second =>
            {
                Assert.Equal("Быстрый рецепт", second.Recipe.Name);
                Assert.Equal(50m, second.Score);
            },
            third =>
            {
                Assert.Equal("Медленный рецепт", third.Recipe.Name);
                Assert.Equal(50m, third.Score);
            });
    }

    [Fact]
    public void Match_OrdersEqualScoreAndTimeByRecipeName()
    {
        var ingredient = Ingredient(1, "Картофель", 2);
        var zeta = Recipe("Яблочный рецепт", 20, 1);
        var alpha = Recipe("Банановый рецепт", 20, 1);

        var results = matcher.Match([zeta, alpha], [ingredient], [1]);

        Assert.Equal("Банановый рецепт", results[0].Recipe.Name);
        Assert.Equal("Яблочный рецепт", results[1].Recipe.Name);
    }

    [Fact]
    public void Match_WithNullArguments_ThrowsArgumentNullException()
    {
        var recipe = Recipe("Тест", 10, 1);
        var ingredient = Ingredient(1, "Картофель", 2);

        Assert.Throws<ArgumentNullException>(() => matcher.Match(null!, [ingredient], [1]));
        Assert.Throws<ArgumentNullException>(() => matcher.Match([recipe], null!, [1]));
        Assert.Throws<ArgumentNullException>(() => matcher.Match([recipe], [ingredient], null!));
    }

    private static Ingredient Ingredient(int id, string name, int weight, bool isBasic = false)
    {
        var ingredient = new Ingredient(name, weight, isBasic);
        (typeof(Entity<int>).GetProperty("Id")
            ?? throw new InvalidOperationException("Не найдено свойство Entity.Id."))
            .SetValue(ingredient, id);
        return ingredient;
    }

    private static Recipe Recipe(string name, int time, params int[] ingredientIds)
    {
        var recipe = new Recipe(name, time, "Основное блюдо", "Домашнее", false);
        recipe.SetRecipeIngredients(ingredientIds.Select(id => new RecipeIngredient(id, 1, "шт.")));
        return recipe;
    }
}
