using System.Text.Json;
using CookApp.Domain.Recipes_Data;
using CookApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace CookApp.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261208000100_InitialSqlite")]
public partial class InitialSqlite
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "8.0.33");

        modelBuilder.Entity("CookApp.Domain.Ingredient", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property<bool>("IsBasic").HasColumnType("INTEGER");
            entity.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            entity.Property<int>("WeightScore").HasColumnType("INTEGER");
            entity.HasKey("Id");
            entity.HasIndex("Name").IsUnique();
            entity.ToTable("Ingredients", table => table.HasCheckConstraint("CK_Ingredients_WeightScore", "WeightScore >= 0 AND WeightScore <= 10"));
            entity.HasData(
                new { Id = 1, IsBasic = true, Name = "Соль", WeightScore = 0 },
                new { Id = 2, IsBasic = true, Name = "Перец черный", WeightScore = 0 },
                new { Id = 3, IsBasic = true, Name = "Вода", WeightScore = 0 },
                new { Id = 4, IsBasic = true, Name = "Растительное масло", WeightScore = 0 });
        });

        modelBuilder.Entity("CookApp.Domain.Recipe", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property<string>("Course").IsRequired().HasMaxLength(60).HasColumnType("TEXT");
            entity.Property<RecipeId?>("DataId")
                .HasConversion(new ValueConverter<RecipeId?, Guid?>(value => value.HasValue ? value.Value.Value : null, value => value.HasValue ? new RecipeId(value.Value) : null))
                .HasColumnType("TEXT");
            entity.Property<bool>("Iterative").HasColumnType("INTEGER");
            entity.Property<string>("Name").IsRequired().HasMaxLength(150).HasColumnType("TEXT");
            entity.Property<int>("TimeMinutes").HasColumnType("INTEGER");
            entity.Property<string>("Type").IsRequired().HasMaxLength(60).HasColumnType("TEXT");
            entity.HasKey("Id");
            entity.HasIndex("DataId").IsUnique();
            entity.ToTable("Recipes", table => table.HasCheckConstraint("CK_Recipes_TimeMinutes", "TimeMinutes > 0 AND TimeMinutes <= 1440"));
        });

        modelBuilder.Entity("CookApp.Domain.Recipes_Data.RecipeData", entity =>
        {
            entity.Property<RecipeId>("Id")
                .HasConversion(new ValueConverter<RecipeId, Guid>(value => value.Value, value => new RecipeId(value)))
                .HasColumnType("TEXT");
            var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            entity.Property<IReadOnlyList<Link>>("Links")
                .HasConversion(new ValueConverter<IReadOnlyList<Link>, string>(
                    value => JsonSerializer.Serialize(value, jsonOptions),
                    value => (IReadOnlyList<Link>)(JsonSerializer.Deserialize<List<Link>>(value, jsonOptions) ?? new List<Link>())))
                .IsRequired().HasColumnType("TEXT");
            entity.Property<IReadOnlyList<Photo>>("Photos")
                .HasConversion(new ValueConverter<IReadOnlyList<Photo>, string>(
                    value => JsonSerializer.Serialize(value, jsonOptions),
                    value => (IReadOnlyList<Photo>)(JsonSerializer.Deserialize<List<Photo>>(value, jsonOptions) ?? new List<Photo>())))
                .IsRequired().HasColumnType("TEXT");
            entity.Property<IReadOnlyList<RecipeStep>>("Steps")
                .HasConversion(new ValueConverter<IReadOnlyList<RecipeStep>, string>(
                    value => JsonSerializer.Serialize(value, jsonOptions),
                    value => (IReadOnlyList<RecipeStep>)(JsonSerializer.Deserialize<List<RecipeStep>>(value, jsonOptions) ?? new List<RecipeStep>())))
                .IsRequired().HasColumnType("TEXT");
            entity.Property<RecipeText>("Text")
                .HasConversion(new ValueConverter<RecipeText, string>(value => value.Value, value => new RecipeText(value)))
                .IsRequired().HasMaxLength(10000).HasColumnType("TEXT").HasColumnName("Text");
            entity.HasKey("Id");
            entity.ToTable("RecipesData");
        });

        modelBuilder.Entity("CookApp.Domain.RecipeIngredient", entity =>
        {
            entity.Property<int>("RecipeId").HasColumnType("INTEGER");
            entity.Property<int>("IngredientId").HasColumnType("INTEGER");
            entity.Property<decimal>("Amount").HasColumnType("TEXT");
            entity.Property<string>("Unit").IsRequired().HasMaxLength(30).HasColumnType("TEXT");
            entity.HasKey("RecipeId", "IngredientId");
            entity.HasIndex("IngredientId");
            entity.ToTable("RecipeIngredients");
        });

        modelBuilder.Entity("CookApp.Domain.Recipe", entity =>
        {
            entity.HasOne("CookApp.Domain.Recipes_Data.RecipeData", "Data")
                .WithOne()
                .HasForeignKey("CookApp.Domain.Recipe", "DataId")
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation("Data");
        });

        modelBuilder.Entity("CookApp.Domain.RecipeIngredient", entity =>
        {
            entity.HasOne("CookApp.Domain.Ingredient", null)
                .WithMany()
                .HasForeignKey("IngredientId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            entity.HasOne("CookApp.Domain.Recipe", null)
                .WithMany("RecipeIngredients")
                .HasForeignKey("RecipeId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("CookApp.Domain.Recipe", entity =>
        {
            entity.Navigation("RecipeIngredients").UsePropertyAccessMode(PropertyAccessMode.Field);
        });
#pragma warning restore 612, 618
    }
}
