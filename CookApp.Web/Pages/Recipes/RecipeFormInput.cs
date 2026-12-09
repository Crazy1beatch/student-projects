using System.ComponentModel.DataAnnotations;

namespace CookApp.Web.Pages.Recipes;

public sealed class RecipeFormInput
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int TimeMinutes { get; set; } = 30;

    [Required, StringLength(60)]
    public string Course { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Type { get; set; } = string.Empty;

    public bool Iterative { get; set; }

    [Required, StringLength(10000)]
    public string Description { get; set; } = string.Empty;

    public List<IngredientRowInput> Ingredients { get; set; } = new() { new() };
    public List<StepRowInput> Steps { get; set; } = new() { new() };
    public string Photos { get; set; } = string.Empty;
    public string Links { get; set; } = string.Empty;
}

public sealed class IngredientRowInput
{
    public int IngredientId { get; set; }

    public decimal Amount { get; set; }

    [StringLength(30)]
    public string Unit { get; set; } = "г";
}

public sealed class StepRowInput
{
    [StringLength(2000)]
    public string Text { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int? TimerMinutes { get; set; }
}
