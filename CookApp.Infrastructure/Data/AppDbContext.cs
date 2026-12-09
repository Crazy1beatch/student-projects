using System.Text.Json;
using CookApp.Domain;
using CookApp.Domain.Recipes_Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CookApp.Infrastructure.Data;

public sealed class AppDbContext : DbContext
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<RecipeData> RecipesData => Set<RecipeData>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureRecipe(modelBuilder);
        ConfigureIngredient(modelBuilder);
        ConfigureRecipeIngredient(modelBuilder);
        ConfigureRecipeData(modelBuilder);
    }

    private static void ConfigureRecipe(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Recipe>();
        entity.ToTable("Recipes");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
        entity.Property(x => x.TimeMinutes).IsRequired();
        entity.ToTable(table => table.HasCheckConstraint("CK_Recipes_TimeMinutes", "TimeMinutes > 0 AND TimeMinutes <= 1440"));
        entity.Property(x => x.Course).HasMaxLength(60).IsRequired();
        entity.Property(x => x.Type).HasMaxLength(60).IsRequired();
        entity.Property(x => x.Iterative).IsRequired();

        var dataIdConverter = new ValueConverter<RecipeId?, Guid?>(
            value => value.HasValue ? value.Value.Value : null,
            value => value.HasValue ? new RecipeId(value.Value) : null);
        entity.Property(x => x.DataId).HasConversion(dataIdConverter);
        entity.HasOne(x => x.Data)
            .WithOne()
            .HasForeignKey<Recipe>(x => x.DataId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(x => x.RecipeIngredients)
            .WithOne()
            .HasForeignKey("RecipeId")
            .OnDelete(DeleteBehavior.Cascade);
        entity.Navigation(x => x.RecipeIngredients)
            .HasField("recipeIngredients")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureIngredient(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Ingredient>();
        entity.ToTable("Ingredients");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Id).ValueGeneratedOnAdd();
        entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
        entity.HasIndex(x => x.Name).IsUnique();
        entity.Property(x => x.WeightScore).IsRequired();
        entity.Property(x => x.IsBasic).IsRequired();
        entity.ToTable(table => table.HasCheckConstraint("CK_Ingredients_WeightScore", "WeightScore >= 0 AND WeightScore <= 10"));

        entity.HasData(
            new { Id = 1, Name = "Соль", WeightScore = 0, IsBasic = true },
            new { Id = 2, Name = "Перец черный", WeightScore = 0, IsBasic = true },
            new { Id = 3, Name = "Вода", WeightScore = 0, IsBasic = true },
            new { Id = 4, Name = "Растительное масло", WeightScore = 0, IsBasic = true });
    }

    private static void ConfigureRecipeIngredient(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<RecipeIngredient>();
        entity.ToTable("RecipeIngredients");
        entity.Property<int>("RecipeId");
        entity.HasKey("RecipeId", nameof(RecipeIngredient.IngredientId));
        entity.Property(x => x.IngredientId).IsRequired();
        entity.Property(x => x.Amount).IsRequired();
        entity.Property(x => x.Unit).HasMaxLength(30).IsRequired();
        entity.HasOne<Ingredient>()
            .WithMany()
            .HasForeignKey(x => x.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureRecipeData(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<RecipeData>();
        entity.ToTable("RecipesData");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Id)
            .HasConversion(value => value.Value, value => new RecipeId(value));
        entity.Property(x => x.Text)
            .HasConversion(value => value.Value, value => new RecipeText(value))
            .HasColumnName("Text")
            .HasMaxLength(RecipeText.MaxLength)
            .IsRequired();

        var photosComparer = new ValueComparer<IReadOnlyList<Photo>>(
            (left, right) => left!.SequenceEqual(right!),
            value => value!.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            value => value!.ToList());
        var linksComparer = new ValueComparer<IReadOnlyList<Link>>(
            (left, right) => left!.SequenceEqual(right!),
            value => value!.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            value => value!.ToList());
        var stepsComparer = new ValueComparer<IReadOnlyList<RecipeStep>>(
            (left, right) => left!.SequenceEqual(right!),
            value => value!.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            value => value!.ToList());

        entity.Property(x => x.Photos)
            .HasField("photos")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasConversion(
                value => JsonSerializer.Serialize(value, JsonOptions),
                value => (IReadOnlyList<Photo>)(JsonSerializer.Deserialize<List<Photo>>(value, JsonOptions) ?? new List<Photo>()))
            .Metadata.SetValueComparer(photosComparer);
        entity.Property(x => x.Links)
            .HasField("links")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasConversion(
                value => JsonSerializer.Serialize(value, JsonOptions),
                value => (IReadOnlyList<Link>)(JsonSerializer.Deserialize<List<Link>>(value, JsonOptions) ?? new List<Link>()))
            .Metadata.SetValueComparer(linksComparer);
        entity.Property(x => x.Steps)
            .HasField("steps")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasConversion(
                value => JsonSerializer.Serialize(value, JsonOptions),
                value => (IReadOnlyList<RecipeStep>)(JsonSerializer.Deserialize<List<RecipeStep>>(value, JsonOptions) ?? new List<RecipeStep>()))
            .Metadata.SetValueComparer(stepsComparer);
    }
}
