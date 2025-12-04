using Microsoft.EntityFrameworkCore;
using mealmate.Data;
using mealmate.Models;

namespace mealmate.Services
{
    public class MealService : IMealService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MealService> _logger;
        private readonly IPantryService _pantryService;
        private readonly ISpoonacularService _spoonacularService;
        private readonly IRecipeRecommendationService _recommendationService;

        public MealService(
            ApplicationDbContext context,
            ILogger<MealService> logger,
            IPantryService pantryService,
            ISpoonacularService spoonacularService,
            IRecipeRecommendationService recommendationService)
        {
            _context = context;
            _logger = logger;
            _pantryService = pantryService;
            _spoonacularService = spoonacularService;
            _recommendationService = recommendationService;
        }

        public async Task<Meal> LogMealAsync(
            string userId,
            int spoonacularRecipeId,
            string mealName,
            string mealType,
            decimal calories,
            decimal protein,
            decimal carbs,
            decimal fat,
            int servings = 1,
            DateTime? cookedAt = null)
        {
            try
            {
                // Find or create Recipe record
                var recipe = await _context.Recipes
                    .FirstOrDefaultAsync(r => r.SpoonacularId == spoonacularRecipeId);

                if (recipe == null)
                {
                    // Fetch recipe details to get CookTime
                    var recipeDetails = await _spoonacularService.GetRecipeDetailsAsync(spoonacularRecipeId);
                    var cookTime = recipeDetails?.ReadyInMinutes ?? 0;

                    recipe = new Recipe
                    {
                        UserId = userId,
                        Name = mealName,
                        SpoonacularId = spoonacularRecipeId,
                        Calories = (int)calories,
                        Protein = (int)protein,
                        Carbs = (int)carbs,
                        Fat = (int)fat,
                        CookTime = cookTime,
                        Difficulty = CalculateDifficulty(cookTime),
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Recipes.Add(recipe);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    // Update cached nutrition data if not set
                    if (recipe.Calories == null)
                    {
                        recipe.Calories = (int)calories;
                        recipe.Protein = (int)protein;
                        recipe.Carbs = (int)carbs;
                        recipe.Fat = (int)fat;
                        recipe.UpdatedAt = DateTime.UtcNow;
                        await _context.SaveChangesAsync();
                    }
                }

                // Create Meal record
                var meal = new Meal
                {
                    UserId = userId,
                    RecipeId = recipe.Id,
                    MealName = mealName,
                    MealType = mealType,
                    CookedAt = cookedAt ?? DateTime.UtcNow,
                    Calories = (int)calories,
                    Protein = (int)protein,
                    Carbs = (int)carbs,
                    Fat = (int)fat,
                    Servings = servings
                };

                _context.Meals.Add(meal);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Logged meal: {mealName} ({calories} cal) for user {userId}");

                // Deduct pantry ingredients (non-blocking - log errors but don't fail)
                try
                {
                    await DeductPantryIngredientsAsync(userId, spoonacularRecipeId, servings);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Failed to deduct pantry ingredients for meal {mealName}, but meal was logged successfully");
                }

                return meal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error logging meal for user {userId}");
                throw;
            }
        }

        public async Task<List<Meal>> GetMealsByDateAsync(string userId, DateTime date)
        {
            try
            {
                var startOfDay = date.Date;
                var endOfDay = startOfDay.AddDays(1);

                return await _context.Meals
                    .Where(m => m.UserId == userId
                        && m.CookedAt >= startOfDay
                        && m.CookedAt < endOfDay)
                    .Include(m => m.Recipe)
                    .OrderBy(m => m.CookedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting meals by date for user {userId}");
                return new List<Meal>();
            }
        }

        public async Task<(int calories, int protein, int carbs, int fat)> GetDailyNutritionAsync(
            string userId,
            DateTime date)
        {
            try
            {
                var meals = await GetMealsByDateAsync(userId, date);

                var totalCalories = meals.Sum(m => m.Calories ?? 0);
                var totalProtein = meals.Sum(m => m.Protein ?? 0);
                var totalCarbs = meals.Sum(m => m.Carbs ?? 0);
                var totalFat = meals.Sum(m => m.Fat ?? 0);

                return (totalCalories, totalProtein, totalCarbs, totalFat);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calculating daily nutrition for user {userId}");
                return (0, 0, 0, 0);
            }
        }

        public async Task<List<Meal>> GetMealsByTypeAndDateAsync(
            string userId,
            DateTime date,
            string mealType)
        {
            try
            {
                var startOfDay = date.Date;
                var endOfDay = startOfDay.AddDays(1);

                return await _context.Meals
                    .Where(m => m.UserId == userId
                        && m.CookedAt >= startOfDay
                        && m.CookedAt < endOfDay
                        && m.MealType.ToLower() == mealType.ToLower())
                    .Include(m => m.Recipe)
                    .OrderBy(m => m.CookedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting meals by type and date for user {userId}");
                return new List<Meal>();
            }
        }

        public async Task<bool> DeleteMealAsync(int mealId, string userId)
        {
            try
            {
                var meal = await _context.Meals
                    .FirstOrDefaultAsync(m => m.Id == mealId && m.UserId == userId);

                if (meal == null)
                {
                    _logger.LogWarning($"Meal {mealId} not found for user {userId}");
                    return false;
                }

                _context.Meals.Remove(meal);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Deleted meal {mealId} for user {userId}");

                // Note: Pantry restoration not implemented in this version
                // User can manually adjust pantry if they delete a meal by mistake

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting meal {mealId} for user {userId}");
                return false;
            }
        }

        /// <summary>
        /// Deducts ingredients from user's pantry when a meal is logged
        /// </summary>
        private async Task DeductPantryIngredientsAsync(string userId, int spoonacularRecipeId, int servings)
        {
            try
            {
                // 1. Fetch recipe details from Spoonacular API
                var recipeDetails = await _spoonacularService.GetRecipeDetailsAsync(spoonacularRecipeId);
                if (recipeDetails == null || recipeDetails.Ingredients == null || !recipeDetails.Ingredients.Any())
                {
                    _logger.LogWarning($"No ingredients found for recipe {spoonacularRecipeId}");
                    return;
                }

                // 2. Get user's pantry items
                var pantryItems = await _pantryService.GetItemsByUserAndTypeAsync(userId, PantryItemType.Pantry);
                var fridgeItems = await _pantryService.GetItemsByUserAndTypeAsync(userId, PantryItemType.Fridge);
                var allPantryItems = pantryItems.Concat(fridgeItems).ToList();

                if (!allPantryItems.Any())
                {
                    _logger.LogWarning($"User {userId} has no pantry items to deduct from");
                    return;
                }

                int itemsDeducted = 0;

                // 3. For each recipe ingredient, find matching pantry item and deduct
                foreach (var ingredient in recipeDetails.Ingredients)
                {
                    // Find matching pantry item (case-insensitive substring matching)
                    var matchingPantryItem = allPantryItems.FirstOrDefault(p =>
                        p.Name.Contains(ingredient.Name, StringComparison.OrdinalIgnoreCase) ||
                        ingredient.Name.Contains(p.Name, StringComparison.OrdinalIgnoreCase));

                    if (matchingPantryItem == null)
                    {
                        // No matching pantry item found - this is expected for items user doesn't track
                        continue;
                    }

                    // Parse amount from string (e.g., "1.5", "2")
                    if (!double.TryParse(ingredient.Amount, out double parsedAmount))
                    {
                        _logger.LogDebug($"Could not parse amount '{ingredient.Amount}' for ingredient '{ingredient.Name}'");
                        continue;
                    }

                    // Calculate amount to deduct (multiply by servings)
                    double amountToDeduct = parsedAmount * servings;

                    // Simple unit matching - deduct if units match or are similar
                    bool unitsCompatible = string.IsNullOrEmpty(matchingPantryItem.Unit) ||
                                           string.IsNullOrEmpty(ingredient.Unit) ||
                                           matchingPantryItem.Unit.Equals(ingredient.Unit, StringComparison.OrdinalIgnoreCase) ||
                                           AreSimilarUnits(matchingPantryItem.Unit, ingredient.Unit);

                    if (unitsCompatible)
                    {
                        // Deduct the amount
                        matchingPantryItem.Quantity -= amountToDeduct;

                        // If quantity goes negative or to zero, delete the item
                        if (matchingPantryItem.Quantity <= 0)
                        {
                            await _pantryService.DeletePantryItemAsync(matchingPantryItem.Id, userId);
                            _logger.LogInformation($"Deleted pantry item '{matchingPantryItem.Name}' (quantity depleted)");
                        }
                        else
                        {
                            await _pantryService.UpdatePantryItemAsync(matchingPantryItem);
                            _logger.LogInformation($"Deducted {amountToDeduct} {ingredient.Unit} of '{matchingPantryItem.Name}' (remaining: {matchingPantryItem.Quantity})");
                        }

                        itemsDeducted++;
                    }
                    else
                    {
                        _logger.LogDebug($"Unit mismatch for '{ingredient.Name}': pantry has '{matchingPantryItem.Unit}', recipe needs '{ingredient.Unit}'");
                    }
                }

                _logger.LogInformation($"Deducted {itemsDeducted} ingredients from pantry for recipe {spoonacularRecipeId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deducting pantry ingredients for recipe {spoonacularRecipeId}");
                throw; // Re-throw to be caught by the calling method
            }
        }

        /// <summary>
        /// Simple unit similarity check (e.g., "cup" ~ "cups", "oz" ~ "ounce")
        /// </summary>
        private bool AreSimilarUnits(string unit1, string unit2)
        {
            if (string.IsNullOrEmpty(unit1) || string.IsNullOrEmpty(unit2))
                return false;

            // Normalize to lowercase and trim
            unit1 = unit1.ToLower().Trim();
            unit2 = unit2.ToLower().Trim();

            // Exact match
            if (unit1 == unit2)
                return true;

            // Plural forms
            if (unit1 == unit2 + "s" || unit2 == unit1 + "s")
                return true;

            // Common synonyms
            var synonyms = new Dictionary<string, string[]>
            {
                { "oz", new[] { "ounce", "ounces" } },
                { "lb", new[] { "pound", "pounds" } },
                { "g", new[] { "gram", "grams" } },
                { "kg", new[] { "kilogram", "kilograms" } },
                { "ml", new[] { "milliliter", "milliliters" } },
                { "l", new[] { "liter", "liters" } },
                { "tsp", new[] { "teaspoon", "teaspoons" } },
                { "tbsp", new[] { "tablespoon", "tablespoons" } },
                { "cup", new[] { "cups", "c" } }
            };

            foreach (var kvp in synonyms)
            {
                if ((unit1 == kvp.Key && kvp.Value.Contains(unit2)) ||
                    (unit2 == kvp.Key && kvp.Value.Contains(unit1)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Calculates recipe difficulty based on cook time
        /// </summary>
        private string CalculateDifficulty(int cookTimeMinutes)
        {
            if (cookTimeMinutes <= 20) return "Easy";
            if (cookTimeMinutes <= 45) return "Medium";
            return "Hard";
        }
    }
}
