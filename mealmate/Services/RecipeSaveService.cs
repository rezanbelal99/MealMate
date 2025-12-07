using Microsoft.EntityFrameworkCore;
using mealmate.Data;
using mealmate.Models;

namespace mealmate.Services
{
    public class RecipeSaveService : IRecipeSaveService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RecipeSaveService> _logger;

        public RecipeSaveService(ApplicationDbContext context, ILogger<RecipeSaveService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> SaveRecipeForUserAsync(string userId, int spoonacularRecipeId, string recipeName, string imageUrl)
        {
            try
            {
                // Check if already saved
                var existingRecipe = await _context.SavedRecipes
                    .FirstOrDefaultAsync(sr => sr.UserId == userId && sr.SpoonacularRecipeId == spoonacularRecipeId);

                if (existingRecipe != null)
                {
                    _logger.LogInformation($"Recipe {spoonacularRecipeId} already saved for user {userId}");
                    return false; // Already exists - idempotent
                }

                // Create new saved recipe
                var savedRecipe = new SavedRecipe
                {
                    UserId = userId,
                    SpoonacularRecipeId = spoonacularRecipeId,
                    RecipeName = recipeName,
                    RecipeImageUrl = imageUrl,
                    SavedAt = DateTime.UtcNow
                };

                _context.SavedRecipes.Add(savedRecipe);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Recipe {spoonacularRecipeId} saved for user {userId}");
                return true; // Newly saved
            }
            catch (DbUpdateException ex)
            {
                // Handle unique constraint violations
                _logger.LogError(ex, $"Error saving recipe {spoonacularRecipeId} for user {userId}");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Unexpected error saving recipe {spoonacularRecipeId} for user {userId}");
                return false;
            }
        }

        public async Task<bool> UnsaveRecipeAsync(string userId, int spoonacularRecipeId)
        {
            try
            {
                var savedRecipe = await _context.SavedRecipes
                    .FirstOrDefaultAsync(sr => sr.UserId == userId && sr.SpoonacularRecipeId == spoonacularRecipeId);

                if (savedRecipe == null)
                {
                    _logger.LogInformation($"Recipe {spoonacularRecipeId} not found for user {userId}");
                    return false; // Not found
                }

                _context.SavedRecipes.Remove(savedRecipe);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Recipe {spoonacularRecipeId} unsaved for user {userId}");
                return true; // Successfully removed
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error unsaving recipe {spoonacularRecipeId} for user {userId}");
                return false;
            }
        }

        public async Task<List<SavedRecipe>> GetSavedRecipesForUserAsync(string userId, int skip = 0, int take = 50)
        {
            try
            {
                return await _context.SavedRecipes
                    .Where(sr => sr.UserId == userId)
                    .OrderByDescending(sr => sr.SavedAt)
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting saved recipes for user {userId}");
                return new List<SavedRecipe>();
            }
        }

        public async Task<List<SavedRecipe>> GetLatestSavedRecipesAsync(string userId, int count)
        {
            try
            {
                return await _context.SavedRecipes
                    .Where(sr => sr.UserId == userId)
                    .OrderByDescending(sr => sr.SavedAt)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting latest saved recipes for user {userId}");
                return new List<SavedRecipe>();
            }
        }

        public async Task<bool> IsRecipeSavedAsync(string userId, int spoonacularRecipeId)
        {
            try
            {
                return await _context.SavedRecipes
                    .AnyAsync(sr => sr.UserId == userId && sr.SpoonacularRecipeId == spoonacularRecipeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking if recipe {spoonacularRecipeId} is saved for user {userId}");
                return false;
            }
        }

        public async Task<int> GetSavedRecipesCountAsync(string userId)
        {
            try
            {
                return await _context.SavedRecipes
                    .Where(sr => sr.UserId == userId)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting saved recipes count for user {userId}");
                return 0;
            }
        }
    }
}
