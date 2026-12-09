using CookApp.Application.Recipes.Abstractions;
using CookApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CookApp.Infrastructure.Repositories;

/// <summary>EF Core реализация запросов к каталогу ингредиентов.</summary>
public sealed class EfIngredientRepository : IIngredientRepository
{
    private readonly AppDbContext dbContext;

    public EfIngredientRepository(AppDbContext dbContext) =>
        this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

    public async Task<IReadOnlyList<CookApp.Domain.Ingredient>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Ingredients.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlySet<int>> GetExistingIdsAsync(
        IEnumerable<int> ingredientIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ingredientIds);
        var ids = ingredientIds.Distinct().ToArray();
        if (ids.Length == 0)
            return new HashSet<int>();

        var existingIds = await dbContext.Ingredients
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        return existingIds.ToHashSet();
    }

    public async Task<IReadOnlyDictionary<int, string>> GetNamesByIdsAsync(
        IEnumerable<int> ingredientIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ingredientIds);
        var ids = ingredientIds.Distinct().ToArray();
        if (ids.Length == 0)
            return new Dictionary<int, string>();

        return await dbContext.Ingredients
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Name, cancellationToken);
    }
}
