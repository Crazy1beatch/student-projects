using CookApp.Application.Recipes.Abstractions;
using CookApp.Domain;
using CookApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CookApp.Infrastructure.Repositories;

/// <summary>EF Core реализация репозитория рецептов.</summary>
public sealed class EfRecipeRepository : IRecipeRepository
{
    private readonly AppDbContext dbContext;

    public EfRecipeRepository(AppDbContext dbContext) =>
        this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

    public async Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Recipes
            .AsNoTracking()
            .Include(x => x.Data)
            .Include(x => x.RecipeIngredients)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

    public Task<Recipe?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Recipes
            .Include(x => x.Data)
            .Include(x => x.RecipeIngredients)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        await dbContext.Recipes.AddAsync(recipe, cancellationToken);
    }

    public void Remove(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        if (recipe.Data is not null)
            dbContext.RecipesData.Remove(recipe.Data);

        dbContext.Recipes.Remove(recipe);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
