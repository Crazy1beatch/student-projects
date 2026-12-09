using CookApp.Application.Recipes.Services;
using CookApp.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookApp.Web.Pages.Recipes;

public class DetailsModel : PageModel
{
    private readonly IRecipeService recipeService;

    public Recipe Recipe { get; private set; } = null!;
    public IReadOnlyDictionary<int, string> IngredientNames { get; private set; }
        = new Dictionary<int, string>();

    public DetailsModel(IRecipeService recipeService) =>
        this.recipeService = recipeService ?? throw new ArgumentNullException(nameof(recipeService));

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            Recipe = await recipeService.GetByIdAsync(id, cancellationToken);
        }
        catch (RecipeNotFoundException)
        {
            return NotFound();
        }

        IngredientNames = await recipeService.GetIngredientNamesAsync(
            Recipe.RecipeIngredients.Select(x => x.IngredientId), cancellationToken);

        return Page();
    }
}
