using CookApp.Application.Recipes.Abstractions;
using CookApp.Application.Recipes.Services;
using CookApp.Infrastructure.Data;
using CookApp.Infrastructure.Repositories;
using CookApp.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace CookApp.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorPages();
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        builder.Services.AddScoped<IRecipeRepository, EfRecipeRepository>();
        builder.Services.AddScoped<IIngredientRepository, EfIngredientRepository>();
        builder.Services.AddScoped<IRecipeService, RecipeService>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.Migrate();
            await DemoDataSeeder.SeedAsync(dbContext);
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();
        app.MapRazorPages();
        app.Run();
    }
}
