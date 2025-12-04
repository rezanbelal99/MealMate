using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using mealmate.Data;
using mealmate.Services;
using mealmate.ViewModels;

namespace mealmate.Controllers
{
    [Authorize]
    public class SavedRecipesController : Controller
    {
        private readonly IRecipeSaveService _recipeSaveService;
        private readonly ISpoonacularService _spoonacularService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<SavedRecipesController> _logger;

        public SavedRecipesController(
            IRecipeSaveService recipeSaveService,
            ISpoonacularService spoonacularService,
            UserManager<ApplicationUser> userManager,
            ILogger<SavedRecipesController> logger)
        {
            _recipeSaveService = recipeSaveService;
            _spoonacularService = spoonacularService;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: SavedRecipes/Index
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            try
            {
                // Get saved recipes from database
                var savedRecipes = await _recipeSaveService.GetSavedRecipesForUserAsync(userId);

                // Convert to RecipeCardViewModel
                var recipeCards = savedRecipes.Select(sr => new RecipeCardViewModel
                {
                    Id = sr.SpoonacularRecipeId ?? 0,
                    Title = sr.RecipeName,
                    Image = sr.RecipeImageUrl ?? "",
                    IsSaved = true,
                    // Note: Full recipe details would require additional Spoonacular API call
                    // For now, we show basic info from saved data
                    Summary = "",
                    ReadyInMinutes = 0,
                    Servings = 0,
                    Calories = 0,
                    Difficulty = "Medium"
                }).ToList();

                var viewModel = new SavedRecipesViewModel
                {
                    SavedRecipes = recipeCards,
                    TotalCount = savedRecipes.Count
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading saved recipes for user {UserId}", userId);
                TempData["Error"] = "An error occurred while loading your saved recipes.";
                return View(new SavedRecipesViewModel());
            }
        }

        // POST: SavedRecipes/Save
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveRecipeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid request" });
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "User not authenticated" });
            }

            try
            {
                var isNewlySaved = await _recipeSaveService.SaveRecipeForUserAsync(
                    userId,
                    request.SpoonacularRecipeId,
                    request.RecipeName,
                    request.RecipeImageUrl);

                if (isNewlySaved)
                {
                    return Json(new { success = true, message = "Recipe saved!", isSaved = true });
                }
                else
                {
                    return Json(new { success = true, message = "Already saved", isSaved = true });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving recipe {RecipeId} for user {UserId}",
                    request.SpoonacularRecipeId, userId);
                return Json(new { success = false, message = "Failed to save recipe" });
            }
        }

        // POST: SavedRecipes/Unsave
        [HttpPost]
        public async Task<IActionResult> Unsave([FromBody] UnsaveRecipeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid request" });
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "User not authenticated" });
            }

            try
            {
                var wasRemoved = await _recipeSaveService.UnsaveRecipeAsync(userId, request.SpoonacularRecipeId);

                if (wasRemoved)
                {
                    return Json(new { success = true, message = "Recipe removed", isSaved = false });
                }
                else
                {
                    return Json(new { success = true, message = "Recipe not found", isSaved = false });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unsaving recipe {RecipeId} for user {UserId}",
                    request.SpoonacularRecipeId, userId);
                return Json(new { success = false, message = "Failed to remove recipe" });
            }
        }

        // GET: SavedRecipes/CheckSaved?recipeId=123
        [HttpGet]
        public async Task<IActionResult> CheckSaved(int recipeId)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { isSaved = false });
            }

            try
            {
                var isSaved = await _recipeSaveService.IsRecipeSavedAsync(userId, recipeId);
                return Json(new { isSaved });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if recipe {RecipeId} is saved for user {UserId}",
                    recipeId, userId);
                return Json(new { isSaved = false });
            }
        }
    }
}
