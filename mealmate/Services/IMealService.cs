using mealmate.Models;

namespace mealmate.Services
{
    public interface IMealService
    {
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
        
        Task<List<Meal>> GetMealsByDateAsync(string userId, DateTime date);
        
        Task<(int calories, int protein, int carbs, int fat)> GetDailyNutritionAsync(
            string userId,
            DateTime date);

        
        Task<List<Meal>> GetMealsByTypeAndDateAsync(
            string userId,
            DateTime date,
            string mealType);

        
        Task<bool> DeleteMealAsync(int mealId, string userId);
    }
}
