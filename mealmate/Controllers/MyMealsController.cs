using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mealmate.Data;
using mealmate.Models;
using mealmate.Services;
using mealmate.ViewModels;

namespace mealmate.Controllers
{
    [Authorize]
    public class MyMealsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISpoonacularService _spoonacularService;

        public MyMealsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ISpoonacularService spoonacularService)
        {
            _context = context;
            _userManager = userManager;
            _spoonacularService = spoonacularService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var goals = await _context.NutritionGoals
                .FirstOrDefaultAsync(n => n.ApplicationUserId == user.Id)
                ?? new NutritionGoals
                {
                    DailyCalories = 2000,
                    Protein = 150,
                    Carbs = 200,
                    Fat = 70
                };

            var viewModel = new MyMealsViewModel
            {
                Goals = new GoalsViewModel
                {
                    DailyCalories = goals.DailyCalories,
                    Protein = goals.Protein,
                    Carbs = goals.Carbs,
                    Fat = goals.Fat
                },
                Current = new CurrentIntakeViewModel
                {
                    Calories = 1420,
                    Protein = 85,
                    Carbs = 140,
                    Fat = 45
                }
            };

            return View(viewModel);
        }

        // ✅ Denne brukes av JavaScript (fetch)
        [HttpPost]
        [AllowAnonymous] // Fjern dette hvis du vil kreve innlogging
        public async Task<IActionResult> Search([FromBody] RecipeFilterViewModel filters)
        {
            try
            {
                if (filters == null || string.IsNullOrEmpty(filters.Type))
                    return Json(new { success = false, message = "Meal type is missing." });

                var result = await _spoonacularService.SearchRecipesAsync(filters, 0, 9);

                if (result?.Recipes == null || !result.Recipes.Any())
                    return Json(new { success = false, message = "No recipes found for this meal type." });

                return Json(new { success = true, data = new { recipes = result.Recipes } });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching recipes: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while fetching recipes." });
            }
        }

        // 💡 Behold denne som test-endpoint (frivillig)
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> TestMealRecipes(string mealType)
        {
            if (string.IsNullOrEmpty(mealType))
                return Json(new { success = false, message = "Måltidstype mangler" });

            try
            {
                var filters = new RecipeFilterViewModel
                {
                    SearchQuery = "",
                    Type = mealType.ToLower()
                };

                var recipesViewModel = await _spoonacularService.SearchRecipesAsync(filters, 0, 5);

                return Json(new
                {
                    success = true,
                    mealType = mealType,
                    count = recipesViewModel?.Recipes?.Count ?? 0,
                    recipes = recipesViewModel?.Recipes
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
