using CookApp.Application.Recipes.Abstractions;
using CookApp.Application.Recipes.Services;
using CookApp.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookApp.Web.Pages.Recipes;

public class CreateModel : PageModel
{
    private readonly IRecipeService recipeService;
    private readonly IIngredientRepository ingredientRepository;

    [BindProperty] public RecipeFormInput Input { get; set; } = new();
    public IReadOnlyList<Ingredient> Ingredients { get; private set; } = Array.Empty<Ingredient>();

    public CreateModel(IRecipeService recipeService, IIngredientRepository ingredientRepository)
    {
        this.recipeService = recipeService;
        this.ingredientRepository = ingredientRepository;
    }

    public async Task OnGetAsync(CancellationToken cancellationToken) => await LoadIngredientsAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        await LoadIngredientsAsync(cancellationToken);
        RecipeFormPageHelper.ValidateCollections(Input, ModelState);
        if (!ModelState.IsValid) return Page();

        try
        {
            var recipe = await recipeService.CreateAsync(RecipeFormPageHelper.ToDraft(Input), cancellationToken);
            TempData["SuccessMessage"] = "Рецепт успешно добавлен.";
            return RedirectToPage("/Recipes/Details", new { id = recipe.Id });
        }
        catch (IngredientNotFoundException ex)
        {
            ModelState.AddModelError("Input.Ingredients", ex.Message);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (FormatException ex)
        {
            ModelState.AddModelError(string.Empty, $"Некорректная ссылка: {ex.Message}");
        }
        return Page();
    }

    private async Task LoadIngredientsAsync(CancellationToken cancellationToken) =>
        Ingredients = await ingredientRepository.GetAllAsync(cancellationToken);
}
