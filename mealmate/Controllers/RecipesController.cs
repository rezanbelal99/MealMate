using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mealmate.Data;
using mealmate.Services;
using mealmate.ViewModels;

namespace mealmate.Controllers
{
    [Authorize]
    public class RecipesController : Controller
    {
        private readonly ISpoonacularService _spoonacularService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IPantryService _pantryService;
        private readonly IRecipeSaveService _recipeSaveService;
        private readonly ILogger<RecipesController> _logger;

        public RecipesController(
            ISpoonacularService spoonacularService,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IPantryService pantryService,
            IRecipeSaveService recipeSaveService,
            ILogger<RecipesController> logger)
        {
            _spoonacularService = spoonacularService;
            _userManager = userManager;
            _context = context;
            _pantryService = pantryService;
            _recipeSaveService = recipeSaveService;
            _logger = logger;
        }

        // GET: Recipes
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.Users
                .Include(u => u.NutritionGoals)
                .Include(u => u.DietaryPreferences).ThenInclude(d => d.Allergies)
                .Include(u => u.DietaryPreferences).ThenInclude(d => d.DislikedIngredients)
                .FirstOrDefaultAsync(u => u.Id == _userManager.GetUserId(User));

            // Create default filters based on user preferences
            var filters = new RecipeFilterViewModel();

            if (user != null)
            {
                // Set calorie range based on user's daily calorie goal
                if (user.NutritionGoals != null && user.NutritionGoals.DailyCalories > 0)
                {
                    // Assuming each meal should be about 1/3 of daily calories
                    var mealCalories = user.NutritionGoals.DailyCalories / 3;
                    filters.MaxCalories = mealCalories + 200; // Allow some flexibility
                }

                // Add dietary preferences
                if (user.DietaryPreferences != null && user.DietaryPreferences.Preferences.Any())
                {
                    filters.DietaryRestrictions = user.DietaryPreferences.Preferences.ToList();
                }

                // Add allergies to exclude ingredients
                if (user.DietaryPreferences?.Allergies != null && user.DietaryPreferences.Allergies.Any())
                {
                    filters.ExcludeIngredients = user.DietaryPreferences.Allergies.Select(a => a.Name).ToList();
                }

                // Add disliked ingredients to exclude
                if (user.DietaryPreferences?.DislikedIngredients != null && user.DietaryPreferences.DislikedIngredients.Any())
                {
                    if (filters.ExcludeIngredients == null)
                        filters.ExcludeIngredients = new List<string>();

                    filters.ExcludeIngredients.AddRange(user.DietaryPreferences.DislikedIngredients.Select(d => d.Name));
                }
            }

            // Get initial recipes with default filters
            var recipesViewModel = await _spoonacularService.SearchRecipesAsync(filters, 0, 12);

            // Pass user settings to view for filter initialization
            ViewBag.UserCalories = user?.NutritionGoals?.DailyCalories ?? 2000;
            ViewBag.UserDietaryPreferences = user?.DietaryPreferences?.Preferences ?? new List<string>();
            ViewBag.UserAllergies = user?.DietaryPreferences?.Allergies?.Select(a => a.Name).ToList() ?? new List<string>();
            ViewBag.UserDislikedIngredients = user?.DietaryPreferences?.DislikedIngredients?.Select(d => d.Name).ToList() ?? new List<string>();

            // Check saved status for each recipe
            var userId = _userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(userId))
            {
                foreach (var recipe in recipesViewModel.Recipes)
                {
                    recipe.IsSaved = await _recipeSaveService.IsRecipeSavedAsync(userId, recipe.Id);
                }
            }

            return View(recipesViewModel);
        }

        // POST: Recipes/Search
        [HttpPost]
        public async Task<IActionResult> Search([FromBody] RecipeFilterViewModel filters)
        {
            try
            {
                var recipesViewModel = await _spoonacularService.SearchRecipesAsync(filters, 0, 12);

                // Check saved status for each recipe
                var userId = _userManager.GetUserId(User);
                if (!string.IsNullOrEmpty(userId))
                {
                    foreach (var recipe in recipesViewModel.Recipes)
                    {
                        recipe.IsSaved = await _recipeSaveService.IsRecipeSavedAsync(userId, recipe.Id);
                    }
                }

                return Json(new { success = true, data = recipesViewModel });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching recipes");
                return Json(new { success = false, message = "Error searching recipes" });
            }
        }

        // GET: Recipes/Details/{id}
        [HttpGet]
        public async Task<IActionResult> GetRecipeDetails(int id)
        {
            try
            {
                var recipeDetail = await _spoonacularService.GetRecipeDetailsAsync(id);

                if (recipeDetail == null)
                {
                    return Json(new { success = false, message = "Recipe not found" });
                }

                // Check if recipe is saved
                var userId = _userManager.GetUserId(User);
                var isSaved = false;
                if (!string.IsNullOrEmpty(userId))
                {
                    isSaved = await _recipeSaveService.IsRecipeSavedAsync(userId, id);
                }

                return Json(new { success = true, data = recipeDetail, isSaved });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recipe details");
                return Json(new { success = false, message = "Error loading recipe details" });
            }
        }

        // POST: Recipes/AddToMeal
        [HttpPost]
        public async Task<IActionResult> AddToMeal([FromBody] AddRecipeToMealRequest request)
        {
            try
            {
                // This is a placeholder for now
                // You'll need to implement the meal planning feature later
                // For now, just return success

                _logger.LogInformation($"Recipe {request.RecipeId} added to {request.MealType}");

                return Json(new { success = true, message = $"Recipe added to {request.MealType}!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding recipe to meal");
                return Json(new { success = false, message = "Error adding recipe to meal" });
            }
        }

        // GET: Recipes/GetPantryItems
        [HttpGet]
        public async Task<IActionResult> GetPantryItems()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "User not found" });
                }

                var pantryItems = await _pantryService.GetPantryItemsByUserIdAsync(userId);

                // Always include basic seasonings
                var basicSeasonings = new[] { "salt", "black pepper", "chili powder" };

                // Get unique ingredient names from pantry and add basic seasonings
                var ingredients = pantryItems
                    .Select(p => p.Name)
                    .Concat(basicSeasonings)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToList();

                return Json(new { success = true, data = ingredients });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pantry items");
                return Json(new { success = false, message = "Error loading pantry items" });
            }
        }
    }

    public class AddRecipeToMealRequest
    {
        public int RecipeId { get; set; }
        public string MealType { get; set; } // breakfast, lunch, dinner, snack
        public DateTime? Date { get; set; }
    }
}
