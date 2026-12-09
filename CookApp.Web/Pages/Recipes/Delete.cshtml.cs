using CookApp.Application.Recipes.Services;
using CookApp.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookApp.Web.Pages.Recipes;

public class DeleteModel : PageModel
{
    private readonly IRecipeService recipeService;
    public Recipe Recipe { get; private set; } = null!;

    public DeleteModel(IRecipeService recipeService) => this.recipeService = recipeService;

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        try { Recipe = await recipeService.GetByIdAsync(id, cancellationToken); return Page(); }
        catch (RecipeNotFoundException) { return NotFound(); }
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            await recipeService.DeleteAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Рецепт удалён.";
            return RedirectToPage("/Index");
        }
        catch (RecipeNotFoundException) { return NotFound(); }
    }
}
