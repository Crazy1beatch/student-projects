using CookApp.Application.Recipes.Abstractions;
using CookApp.Application.Recipes.Services;
using CookApp.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookApp.Web.Pages.Recipes;

public class EditModel : PageModel
{
    private readonly IRecipeService recipeService;
    private readonly IIngredientRepository ingredientRepository;

    [BindProperty] public RecipeFormInput Input { get; set; } = new();
    public IReadOnlyList<Ingredient> Ingredients { get; private set; } = Array.Empty<Ingredient>();

    public EditModel(IRecipeService recipeService, IIngredientRepository ingredientRepository)
    {
        this.recipeService = recipeService;
        this.ingredientRepository = ingredientRepository;
    }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        await LoadIngredientsAsync(cancellationToken);
        try { MapRecipe(await recipeService.GetByIdAsync(id, cancellationToken)); }
        catch (RecipeNotFoundException) { return NotFound(); }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        await LoadIngredientsAsync(cancellationToken);
        RecipeFormPageHelper.ValidateCollections(Input, ModelState);
        if (!ModelState.IsValid) return Page();

        try
        {
            await recipeService.UpdateAsync(id, RecipeFormPageHelper.ToDraft(Input), cancellationToken);
            TempData["SuccessMessage"] = "Изменения рецепта сохранены.";
            return RedirectToPage("/Recipes/Details", new { id });
        }
        catch (RecipeNotFoundException) { return NotFound(); }
        catch (IngredientNotFoundException ex) { ModelState.AddModelError("Input.Ingredients", ex.Message); }
        catch (ArgumentException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
        catch (FormatException ex) { ModelState.AddModelError(string.Empty, $"Некорректная ссылка: {ex.Message}"); }
        return Page();
    }

    private void MapRecipe(Recipe recipe)
    {
        Input = new RecipeFormInput
        {
            Name = recipe.Name, TimeMinutes = recipe.TimeMinutes, Course = recipe.Course, Type = recipe.Type,
            Iterative = recipe.Iterative, Description = recipe.Data?.Text.Value ?? string.Empty,
            Ingredients = recipe.RecipeIngredients.Select(x => new IngredientRowInput
                { IngredientId = x.IngredientId, Amount = x.Amount, Unit = x.Unit }).ToList(),
            Steps = recipe.Data?.Steps.OrderBy(x => x.StepNumber).Select(x => new StepRowInput
                { Text = x.Text, TimerMinutes = x.Timer is null ? null : (int)x.Timer.Duration.TotalMinutes }).ToList() ?? new(),
            Photos = string.Join(Environment.NewLine, recipe.Data?.Photos.Select(x => x.Url.ToString()) ?? Array.Empty<string>()),
            Links = string.Join(Environment.NewLine, recipe.Data?.Links.Select(x => x.Url.ToString()) ?? Array.Empty<string>())
        };
        if (Input.Ingredients.Count == 0) Input.Ingredients.Add(new IngredientRowInput());
        if (Input.Steps.Count == 0) Input.Steps.Add(new StepRowInput());
    }

    private async Task LoadIngredientsAsync(CancellationToken cancellationToken) =>
        Ingredients = await ingredientRepository.GetAllAsync(cancellationToken);
}
