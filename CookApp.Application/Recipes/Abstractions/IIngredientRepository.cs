namespace CookApp.Application.Recipes.Abstractions;

/// <summary>Порт для чтения каталога и проверки ингредиентов.</summary>
public interface IIngredientRepository
{
    Task<IReadOnlyList<CookApp.Domain.Ingredient>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlySet<int>> GetExistingIdsAsync(
        IEnumerable<int> ingredientIds,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<int, string>> GetNamesByIdsAsync(
        IEnumerable<int> ingredientIds,
        CancellationToken cancellationToken = default);
}
