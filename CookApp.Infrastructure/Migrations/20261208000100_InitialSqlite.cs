using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CookApp.Infrastructure.Migrations;

public partial class InitialSqlite : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Ingredients",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                WeightScore = table.Column<int>(type: "INTEGER", nullable: false),
                IsBasic = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ingredients", x => x.Id);
                table.CheckConstraint("CK_Ingredients_WeightScore", "WeightScore >= 0 AND WeightScore <= 10");
            });

        migrationBuilder.CreateTable(
            name: "RecipesData",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Text = table.Column<string>(type: "TEXT", maxLength: 10000, nullable: false),
                Photos = table.Column<string>(type: "TEXT", nullable: false),
                Links = table.Column<string>(type: "TEXT", nullable: false),
                Steps = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_RecipesData", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Recipes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                TimeMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                Course = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                Iterative = table.Column<bool>(type: "INTEGER", nullable: false),
                DataId = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recipes", x => x.Id);
                table.CheckConstraint("CK_Recipes_TimeMinutes", "TimeMinutes > 0 AND TimeMinutes <= 1440");
                table.ForeignKey(
                    name: "FK_Recipes_RecipesData_DataId",
                    column: x => x.DataId,
                    principalTable: "RecipesData",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RecipeIngredients",
            columns: table => new
            {
                RecipeId = table.Column<int>(type: "INTEGER", nullable: false),
                IngredientId = table.Column<int>(type: "INTEGER", nullable: false),
                Amount = table.Column<decimal>(type: "TEXT", nullable: false),
                Unit = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeIngredients", x => new { x.RecipeId, x.IngredientId });
                table.ForeignKey(
                    name: "FK_RecipeIngredients_Ingredients_IngredientId",
                    column: x => x.IngredientId,
                    principalTable: "Ingredients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RecipeIngredients_Recipes_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_Name",
            table: "Ingredients",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Recipes_DataId",
            table: "Recipes",
            column: "DataId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredients_IngredientId",
            table: "RecipeIngredients",
            column: "IngredientId");

        migrationBuilder.InsertData(
            table: "Ingredients",
            columns: new[] { "Id", "IsBasic", "Name", "WeightScore" },
            values: new object[,]
            {
                { 1, true, "Соль", 0 },
                { 2, true, "Перец черный", 0 },
                { 3, true, "Вода", 0 },
                { 4, true, "Растительное масло", 0 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "RecipeIngredients");
        migrationBuilder.DropTable(name: "Ingredients");
        migrationBuilder.DropTable(name: "Recipes");
        migrationBuilder.DropTable(name: "RecipesData");
    }
}
