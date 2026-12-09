using CookApp.Application.Recipes.Models;

namespace CookApp.Web.Pages.Recipes;

internal static class RecipeFormPageHelper
{
    public static RecipeDraft ToDraft(RecipeFormInput input) => new(
        input.Name, input.TimeMinutes, input.Course, input.Type, input.Iterative, input.Description,
        input.Ingredients.Where(x => x.IngredientId > 0).Select(x => new RecipeIngredientDraft(x.IngredientId, x.Amount, x.Unit)).ToArray(),
        input.Steps.Where(x => !string.IsNullOrWhiteSpace(x.Text)).Select(x => new RecipeStepDraft(x.Text, x.TimerMinutes)).ToArray(),
        SplitLines(input.Photos), SplitLines(input.Links));

    public static string[] SplitLines(string? value) => (value ?? string.Empty)
        .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static void ValidateCollections(RecipeFormInput input, Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary modelState)
    {
        if (input.Ingredients is null || input.Ingredients.Count == 0 || input.Ingredients.All(x => x.IngredientId == 0))
            modelState.AddModelError("Input.Ingredients", "Добавьте хотя бы один ингредиент.");
        if (input.Ingredients is not null)
        {
            var selected = input.Ingredients.Where(x => x.IngredientId > 0).ToArray();
            if (selected.GroupBy(x => x.IngredientId).Any(g => g.Count() > 1))
                modelState.AddModelError("Input.Ingredients", "Один ингредиент нельзя добавлять несколько раз.");
            foreach (var row in selected)
            {
                if (row.Amount <= 0) modelState.AddModelError("Input.Ingredients", "Количество ингредиента должно быть больше нуля.");
                if (string.IsNullOrWhiteSpace(row.Unit)) modelState.AddModelError("Input.Ingredients", "Укажите единицу измерения.");
            }
        }
        if (input.Steps is null || input.Steps.Count == 0 || input.Steps.All(x => string.IsNullOrWhiteSpace(x.Text)))
            modelState.AddModelError("Input.Steps", "Добавьте хотя бы один шаг приготовления.");
        if (input.Steps is not null && input.Steps.Where(x => !string.IsNullOrWhiteSpace(x.Text)).Any(x => x.TimerMinutes is <= 0))
            modelState.AddModelError("Input.Steps", "Время таймера должно быть больше нуля.");
    }
}
