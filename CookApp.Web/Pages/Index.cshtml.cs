using CookApp.Application.Recipes.Services;
using CookApp.Domain;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookApp.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IRecipeService recipeService;

    public IReadOnlyList<Recipe> Recipes { get; private set; } = Array.Empty<Recipe>();

    public IndexModel(IRecipeService recipeService) =>
        this.recipeService = recipeService ?? throw new ArgumentNullException(nameof(recipeService));

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Recipes = await recipeService.GetAllAsync(cancellationToken);
    }
}
