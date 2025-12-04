using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mealmate.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueSavedRecipeConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SavedRecipes_UserId",
                table: "SavedRecipes");

            migrationBuilder.CreateIndex(
                name: "IX_SavedRecipes_UserId_SpoonacularRecipeId",
                table: "SavedRecipes",
                columns: new[] { "UserId", "SpoonacularRecipeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SavedRecipes_UserId_SpoonacularRecipeId",
                table: "SavedRecipes");

            migrationBuilder.CreateIndex(
                name: "IX_SavedRecipes_UserId",
                table: "SavedRecipes",
                column: "UserId");
        }
    }
}
