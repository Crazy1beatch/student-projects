using CookApp.Domain;

namespace CookApp.Domain.Tests.Domain;

public sealed class RecipeIngredientTests
{
    [Fact]
    public void Constructor_TrimsUnit()
    {
        var item = new RecipeIngredient(1, 2.5m, "  грамм  ");

        Assert.Equal(1, item.IngredientId);
        Assert.Equal(2.5m, item.Amount);
        Assert.Equal("грамм", item.Unit);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositiveIngredientId(int id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RecipeIngredient(id, 1, "шт."));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositiveAmount(decimal amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RecipeIngredient(1, amount, "шт."));
    }

    [Fact]
    public void Constructor_RejectsEmptyUnit()
    {
        Assert.Throws<ArgumentException>(() => new RecipeIngredient(1, 1, " "));
    }
}
