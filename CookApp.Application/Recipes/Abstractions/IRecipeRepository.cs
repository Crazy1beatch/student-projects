using CookApp.Domain;

namespace CookApp.Application.Recipes.Abstractions;

/// <summary>Порт для чтения и сохранения рецептов. Не зависит от конкретной БД.</summary>
public interface IRecipeRepository
{
    Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Recipe?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Recipe recipe, CancellationToken cancellationToken = default);
    void Remove(Recipe recipe);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
