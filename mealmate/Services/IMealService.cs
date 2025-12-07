using mealmate.Models;

namespace mealmate.Services
{
    public interface IMealService
    {
        /// <summary>
        /// Logs a meal consumed by the user
        /// </summary>
        Task<Meal> LogMealAsync(
            string userId,
            int spoonacularRecipeId,
            string mealName,
            string mealType,
            decimal calories,
            decimal protein,
            decimal carbs,
            decimal fat,
            int servings = 1,
            DateTime? cookedAt = null);

        /// <summary>
        /// Gets all meals for a specific user on a specific date
        /// </summary>
        Task<List<Meal>> GetMealsByDateAsync(string userId, DateTime date);

        /// <summary>
        /// Calculates total nutrition consumed on a specific date
        /// </summary>
        Task<(int calories, int protein, int carbs, int fat)> GetDailyNutritionAsync(
            string userId,
            DateTime date);

        /// <summary>
        /// Gets meals for a specific meal type on a date (breakfast, lunch, dinner)
        /// </summary>
        Task<List<Meal>> GetMealsByTypeAndDateAsync(
            string userId,
            DateTime date,
            string mealType);

        /// <summary>
        /// Deletes a logged meal
        /// </summary>
        Task<bool> DeleteMealAsync(int mealId, string userId);
    }
}
