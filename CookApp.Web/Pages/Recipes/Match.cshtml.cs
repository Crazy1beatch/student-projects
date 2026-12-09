using CookApp.Application.Recipes.Models;
using CookApp.Application.Recipes.Services;
using CookApp.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookApp.Web.Pages.Recipes;

public sealed class MatchModel : PageModel
{
    private readonly IRecipeService recipeService;

    [BindProperty]
    public List<int> SelectedIngredientIds { get; set; } = new();

    public IReadOnlyList<Ingredient> Ingredients { get; private set; } = Array.Empty<Ingredient>();
    public IReadOnlyList<RecipeMatchItem>? Results { get; private set; }

    public MatchModel(IRecipeService recipeService) =>
        this.recipeService = recipeService ?? throw new ArgumentNullException(nameof(recipeService));

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Ingredients = await recipeService.GetIngredientsAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        Ingredients = await recipeService.GetIngredientsAsync(cancellationToken);
        try
        {
            Results = await recipeService.MatchRecipesAsync(SelectedIngredientIds, cancellationToken);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }

        return Page();
    }
}
