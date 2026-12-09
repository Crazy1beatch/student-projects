using CookApp.Domain;

namespace CookApp.Domain.Tests.Domain;

public sealed class IngredientTests
{
    [Fact]
    public void Constructor_TrimsNameAndStoresWeight()
    {
        var ingredient = new Ingredient("  Картофель  ", 3);

        Assert.Equal("Картофель", ingredient.Name);
        Assert.Equal(3, ingredient.WeightScore);
        Assert.False(ingredient.IsBasic);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyName_ThrowsArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => new Ingredient(name, 1));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(11)]
    public void Constructor_WithWeightOutsideRange_ThrowsArgumentOutOfRangeException(int weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Ingredient("Картофель", weight));
    }

    [Fact]
    public void BasicIngredient_MustHaveZeroWeight()
    {
        Assert.Throws<ArgumentException>(() => new Ingredient("Соль", 1, isBasic: true));
    }

    [Fact]
    public void ChangeWeight_CannotAssignNonZeroWeightToBasicIngredient()
    {
        var salt = new Ingredient("Соль", 0, isBasic: true);

        Assert.Throws<ArgumentException>(() => salt.ChangeWeight(2));
        Assert.Equal(0, salt.WeightScore);
    }

    [Fact]
    public void Rename_TrimsNewName()
    {
        var ingredient = new Ingredient("Картофель", 2);

        ingredient.Rename("  Батат  ");

        Assert.Equal("Батат", ingredient.Name);
    }
}
