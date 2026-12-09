using CookApp.Domain;
using CookApp.Domain.Recipes_Data;
using CookApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CookApp.Infrastructure.Seeding;

/// <summary>Добавляет демонстрационный каталог и рецепты, не затрагивая данные пользователя.</summary>
public static class DemoDataSeeder
{
    private static readonly (string Name, int Weight)[] DemoIngredients =
    {
        ("Картофель", 2),
        ("Морковь", 2),
        ("Лук", 2),
        ("Чеснок", 3),
        ("Куриное филе", 5),
        ("Яйца", 3),
        ("Молоко", 3),
        ("Мука", 3),
        ("Рис", 3),
        ("Макароны", 2),
        ("Помидоры", 3),
        ("Огурцы", 2),
        ("Сыр", 4),
        ("Сметана", 3),
        ("Сливочное масло", 3),
        ("Говядина", 6),
        ("Шампиньоны", 4),
        ("Болгарский перец", 4),
        ("Хлеб", 2),
        ("Овсяные хлопья", 2),
        ("Банан", 2),
        ("Яблоко", 2),
        ("Лимон", 3),
        ("Зелень", 2),
        ("Креветки", 7),
        ("Киноа", 8)
    };

    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        var existingIngredients = await dbContext.Ingredients
            .ToDictionaryAsync(x => x.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);

        foreach (var (name, weight) in DemoIngredients)
        {
            if (existingIngredients.ContainsKey(name))
                continue;

            var ingredient = new Ingredient(name, weight);
            dbContext.Ingredients.Add(ingredient);
            existingIngredients.Add(name, ingredient);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var existingRecipeNames = await dbContext.Recipes
            .Select(x => x.Name)
            .ToListAsync(cancellationToken);
        var existingNames = existingRecipeNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var recipes = CreateRecipes(existingIngredients);
        foreach (var recipe in recipes)
        {
            if (existingNames.Add(recipe.Name))
                dbContext.Recipes.Add(recipe);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IReadOnlyList<Recipe> CreateRecipes(IReadOnlyDictionary<string, Ingredient> ingredients) =>
        new[]
        {
            CreateRecipe(
                "Омлет с помидорами", 15, "Завтрак", "Основное блюдо",
                "Нежный омлет с помидорами. Подходит для быстрого завтрака.",
                ingredients,
                ("Яйца", 2m, "шт."), ("Молоко", 50m, "мл"), ("Помидоры", 1m, "шт."),
                ("Соль", 1m, "щепотка"), ("Перец черный", 1m, "щепотка"), ("Растительное масло", 1m, "ст. л."),
                steps: new[] { "Нарежьте помидоры небольшими кусочками.", "Взбейте яйца с молоком, солью и перцем.", "Обжарьте помидоры на масле, залейте яичной смесью и готовьте под крышкой до готовности." }),

            CreateRecipe(
                "Курица с рисом", 40, "Обед", "Основное блюдо",
                "Простое сытное блюдо из куриного филе и риса.",
                ingredients,
                ("Куриное филе", 300m, "г"), ("Рис", 150m, "г"), ("Морковь", 1m, "шт."),
                ("Лук", 1m, "шт."), ("Вода", 350m, "мл"), ("Растительное масло", 1m, "ст. л."), ("Соль", 1m, "по вкусу"),
                steps: new[] { "Нарежьте курицу небольшими кусочками.", "Измельчите лук и морковь, обжарьте их на масле.", "Добавьте курицу и готовьте до изменения цвета.", "Всыпьте промытый рис, влейте воду, посолите и тушите под крышкой до готовности риса." }),

            CreateRecipe(
                "Макароны с сыром", 20, "Обед", "Основное блюдо",
                "Быстрый вариант макарон с нежным сырным соусом.",
                ingredients,
                ("Макароны", 200m, "г"), ("Сыр", 100m, "г"), ("Молоко", 100m, "мл"), ("Сливочное масло", 20m, "г"),
                steps: new[] { "Отварите макароны до готовности и слейте воду.", "Подогрейте молоко со сливочным маслом.", "Добавьте натёртый сыр и перемешайте до однородного соуса.", "Смешайте соус с макаронами." }),

            CreateRecipe(
                "Овсяная каша с бананом", 10, "Завтрак", "Каша",
                "Простая сладкая каша для завтрака.",
                ingredients,
                ("Овсяные хлопья", 60m, "г"), ("Молоко", 200m, "мл"), ("Банан", 1m, "шт."),
                steps: new[] { "Налейте молоко в кастрюлю и доведите до лёгкого кипения.", "Добавьте овсяные хлопья и варите, помешивая, до нужной густоты.", "Нарежьте банан и добавьте в готовую кашу." }),

            CreateRecipe(
                "Картофельный суп", 35, "Обед", "Суп",
                "Домашний овощной суп из доступных продуктов.",
                ingredients,
                ("Картофель", 3m, "шт."), ("Морковь", 1m, "шт."), ("Лук", 1m, "шт."),
                ("Вода", 1.5m, "л"), ("Растительное масло", 1m, "ст. л."), ("Соль", 1m, "по вкусу"),
                steps: new[] { "Нарежьте картофель кубиками.", "Измельчите лук и морковь, слегка обжарьте на масле.", "Доведите воду до кипения, добавьте картофель и овощи.", "Посолите и варите до мягкости картофеля." }),

            CreateRecipe(
                "Салат из огурцов и помидоров", 10, "Ужин", "Салат",
                "Лёгкий свежий салат из овощей и зелени.",
                ingredients,
                ("Огурцы", 2m, "шт."), ("Помидоры", 2m, "шт."), ("Зелень", 15m, "г"),
                ("Сметана", 2m, "ст. л."), ("Соль", 1m, "по вкусу"),
                steps: new[] { "Нарежьте огурцы и помидоры.", "Мелко порубите зелень.", "Смешайте овощи с зеленью, добавьте сметану и соль." }),

            CreateRecipe(
                "Шампиньоны в сметане", 25, "Ужин", "Горячая закуска",
                "Ароматные шампиньоны, тушённые с луком в сметане.",
                ingredients,
                ("Шампиньоны", 300m, "г"), ("Лук", 1m, "шт."), ("Сметана", 3m, "ст. л."),
                ("Растительное масло", 1m, "ст. л."), ("Соль", 1m, "по вкусу"),
                steps: new[] { "Нарежьте шампиньоны пластинками, лук — полукольцами.", "Обжарьте лук на растительном масле.", "Добавьте грибы и готовьте, пока не выпарится лишняя жидкость.", "Добавьте сметану и соль, тушите ещё несколько минут." }),

            CreateRecipe(
                "Блины на молоке", 30, "Завтрак", "Выпечка",
                "Тонкие домашние блины из простого теста.",
                ingredients,
                ("Яйца", 2m, "шт."), ("Молоко", 500m, "мл"), ("Мука", 200m, "г"),
                ("Растительное масло", 2m, "ст. л."), ("Соль", 1m, "щепотка"),
                steps: new[] { "Взбейте яйца с солью.", "Влейте молоко и постепенно добавьте муку, размешивая тесто.", "Добавьте растительное масло.", "Жарьте тонкие блины на хорошо разогретой сковороде с двух сторон." })
        };

    private static Recipe CreateRecipe(
        string name,
        int timeMinutes,
        string course,
        string type,
        string description,
        IReadOnlyDictionary<string, Ingredient> ingredients,
        (string Name, decimal Amount, string Unit) first,
        (string Name, decimal Amount, string Unit) second,
        (string Name, decimal Amount, string Unit) third,
        (string Name, decimal Amount, string Unit)? fourth = null,
        (string Name, decimal Amount, string Unit)? fifth = null,
        (string Name, decimal Amount, string Unit)? sixth = null,
        (string Name, decimal Amount, string Unit)? seventh = null,
        string[]? steps = null)
    {
        var recipe = new Recipe(name, timeMinutes, course, type, iterative: true);
        var ingredientRows = new List<RecipeIngredient>
        {
            ToRecipeIngredient(first, ingredients),
            ToRecipeIngredient(second, ingredients),
            ToRecipeIngredient(third, ingredients)
        };

        if (fourth.HasValue) ingredientRows.Add(ToRecipeIngredient(fourth.Value, ingredients));
        if (fifth.HasValue) ingredientRows.Add(ToRecipeIngredient(fifth.Value, ingredients));
        if (sixth.HasValue) ingredientRows.Add(ToRecipeIngredient(sixth.Value, ingredients));
        if (seventh.HasValue) ingredientRows.Add(ToRecipeIngredient(seventh.Value, ingredients));

        recipe.SetRecipeIngredients(ingredientRows);
        var recipeSteps = (steps ?? Array.Empty<string>())
            .Select((text, index) => new RecipeStep(text, stepNumber: index + 1))
            .ToArray();
        recipe.SetData(RecipeMaker.Create(description, recipeSteps));
        return recipe;
    }

    private static RecipeIngredient ToRecipeIngredient(
        (string Name, decimal Amount, string Unit) row,
        IReadOnlyDictionary<string, Ingredient> ingredients)
    {
        if (!ingredients.TryGetValue(row.Name, out var ingredient))
            throw new InvalidOperationException($"Демо-ингредиент '{row.Name}' отсутствует в каталоге.");

        return new RecipeIngredient(ingredient.Id, row.Amount, row.Unit);
    }
}
