using mealmate.Models;

namespace mealmate.Services
{
    public interface IRecipeSaveService
    {
        /// <summary>
        /// Saves a recipe for a user. Returns true if newly saved, false if already existed (idempotent).
        /// </summary>
        Task<bool> SaveRecipeForUserAsync(string userId, int spoonacularRecipeId, string recipeName, string imageUrl);

        /// <summary>
        /// Removes a saved recipe for a user. Returns true if found and deleted, false if not found.
        /// </summary>
        Task<bool> UnsaveRecipeAsync(string userId, int spoonacularRecipeId);

        /// <summary>
        /// Gets all saved recipes for a user with optional pagination.
        /// </summary>
        Task<List<SavedRecipe>> GetSavedRecipesForUserAsync(string userId, int skip = 0, int take = 50);

        /// <summary>
        /// Gets the latest N saved recipes for a user, ordered by SavedAt descending.
        /// </summary>
        Task<List<SavedRecipe>> GetLatestSavedRecipesAsync(string userId, int count);

        /// <summary>
        /// Checks if a recipe is saved by a user.
        /// </summary>
        Task<bool> IsRecipeSavedAsync(string userId, int spoonacularRecipeId);

        /// <summary>
        /// Gets the count of saved recipes for a user.
        /// </summary>
        Task<int> GetSavedRecipesCountAsync(string userId);
    }
}
