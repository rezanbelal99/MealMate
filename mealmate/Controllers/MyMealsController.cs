using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mealmate.Data;
using mealmate.Models;
using mealmate.Services;
using mealmate.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace mealmate.Controllers;

[Authorize]
public class MyMealsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPantryService _pantryService;
    private readonly ISpoonacularService _spoonacularService;
    private readonly IRecipeRecommendationService _recommendationService;
    private readonly IRecipeSaveService _recipeSaveService;
    private readonly IMealService _mealService;
    private ILogger<MyMealsController> _logger;

    public MyMealsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IPantryService pantryService,
        ISpoonacularService spoonacularService,
        IRecipeRecommendationService recommendationService,
        IRecipeSaveService recipeSaveService,
        IMealService mealService,
        ILogger<MyMealsController> logger)
    {
        _context = context;
        _userManager = userManager;
        _pantryService = pantryService;
        _spoonacularService = spoonacularService;
        _recommendationService = recommendationService;
        _recipeSaveService = recipeSaveService;
        _mealService = mealService;
        _logger = logger;
    }

    // GET: MyMeals
    public async Task<IActionResult> Index([FromQuery] DateTime? date)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Account");

        // Use provided date or default to today
        var selectedDate = date?.Date ?? DateTime.UtcNow.Date;

        // Fetch nutrition goals or use default
        var goals = await _context.NutritionGoals
            .FirstOrDefaultAsync(n => n.ApplicationUserId == user.Id)
            ?? new NutritionGoals
            {
                DailyCalories = 2000,
                Protein = 150,
                Carbs = 200,
                Fat = 70
            };

        // Fetch pantry and fridge items
        var pantryItems = await _pantryService.GetItemsByUserAndTypeAsync(user.Id, PantryItemType.Pantry);
        var fridgeItems = await _pantryService.GetItemsByUserAndTypeAsync(user.Id, PantryItemType.Fridge);

        var stockItems = pantryItems.Concat(fridgeItems)
            .Select(p => new StockItemViewModel
            {
                Name = p.Name,
                Quantity = p.Quantity,
                Type = p.Type.ToString(),
                Unit = p.Unit
            }).ToList();
        

        // Allergy items
        var dietaryPrefs = await _context.DietaryPreferences
            .Include(d => d.Allergies)
            .FirstOrDefaultAsync(d => d.ApplicationUserId == user.Id);

        var allergyNames = dietaryPrefs?.Allergies
            .Select(a => a.Name)
            .ToList() ?? new List<string>();
        

        // SelectedPreferences
        var selectedPreferences = dietaryPrefs?.Preferences ?? new List<string>();

        // Calculate current intake from logged meals for selected date
        var (currentCalories, currentProtein, currentCarbs, currentFat) =
            await _mealService.GetDailyNutritionAsync(user.Id, selectedDate);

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
                Calories = currentCalories,
                Protein = currentProtein,
                Carbs = currentCarbs,
                Fat = currentFat
            },
            PantryItems = stockItems,
            DietaryPreferences = new DietaryPreferencesViewModel
            {
                SelectedPreferences = selectedPreferences,
                Allergies = allergyNames
            },
            CurrentDate = selectedDate
        };

        ViewBag.ShowMissingInfo = true; // For shared recipe card partial

        return View(viewModel);
    }


    [HttpPost("MyMeals/SmartRecipes")]
    [AllowAnonymous]
    public async Task<IActionResult> SmartRecipes([FromQuery] string mealType)
    {
        try
        {
            // 1. Load user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Json(new { success = false, message = "User not logged in" });

            // 2. Load pantry and fridge items with quantity/unit information
            var pantryItems = await _pantryService.GetItemsByUserAndTypeAsync(user.Id, PantryItemType.Pantry);
            var fridgeItems = await _pantryService.GetItemsByUserAndTypeAsync(user.Id, PantryItemType.Fridge);

            // Create structured pantry data for quantity-aware matching
            var pantryIngredients = pantryItems.Concat(fridgeItems)
                .Select(i => new PantryIngredient
                {
                    Name = i.Name.ToLower(),
                    Quantity = i.Quantity,
                    Unit = i.Unit?.ToLower() ?? ""
                })
                .ToList();

            // Keep legacy name-only list for backward compatibility
            var stockItems = pantryIngredients.Select(i => i.Name).ToList();

            // Check if pantry is empty
            if (!stockItems.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Your pantry is empty! Add ingredients to My Kitchen to get personalized recommendations."
                });
            }

            // 3. Load dietary preferences with allergies AND disliked ingredients
            var dietaryPrefs = await _context.DietaryPreferences
                .Include(d => d.Allergies)
                .Include(d => d.DislikedIngredients)
                .FirstOrDefaultAsync(d => d.ApplicationUserId == user.Id);

            // 4. Load nutrition goals
            var nutritionGoals = await _context.NutritionGoals
                .FirstOrDefaultAsync(n => n.ApplicationUserId == user.Id);

            // 5. Extract lists from user preferences
            var allergies = dietaryPrefs?.Allergies
                .Select(a => a.Name.ToLower())
                .ToList() ?? new List<string>();

            var dislikedIngredients = dietaryPrefs?.DislikedIngredients
                .Select(d => d.Name.ToLower())
                .ToList() ?? new List<string>();

            var preferences = dietaryPrefs?.Preferences
                .Select(p => p.ToLower())
                .ToList() ?? new List<string>();

            // 6. Calculate calorie range based on meal type
            var mealCalorieRatios = new Dictionary<string, double>
            {
                { "breakfast", 0.25 },  // 25% of daily calories
                { "lunch", 0.35 },      // 35% of daily calories
                { "dinner", 0.35 },     // 35% of daily calories
                { "dessert", 0.10 },    // 10% of daily calories
                { "snack", 0.10 }       // 10% of daily calories
            };

            var dailyCalories = nutritionGoals?.DailyCalories ?? 2000;
            var normalizedMealType = mealType?.ToLower() ?? "lunch";
            var targetCalories = dailyCalories * mealCalorieRatios.GetValueOrDefault(normalizedMealType, 0.30);

            var minCalories = (int)(targetCalories - 200);  // ±200 calorie flexibility
            var maxCalories = (int)(targetCalories + 200);

            // 7. Build Spoonacular filters
            var filters = new RecipeFilterViewModel
            {
                MealType = normalizedMealType,
                DietaryRestrictions = preferences,      // Maps to 'diet' param
                Intolerances = allergies,               // Maps to 'intolerances' param (stricter, medical)
                ExcludeIngredients = dislikedIngredients, // Maps to 'excludeIngredients' param (taste-based)
                MinCalories = minCalories,
                MaxCalories = maxCalories
            };

            _logger.LogInformation($"SmartRecipes: mealType={normalizedMealType}, calories={minCalories}-{maxCalories}, diet={string.Join(",", preferences)}, intolerances={string.Join(",", allergies)}");

            // 8. Call Spoonacular API (request 20 recipes to conserve API points)
            var recipes = await _spoonacularService.SearchRecipesAsync(filters, 0, 20);

            if (!recipes.Recipes.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No recipes found matching your dietary preferences and restrictions. Try adjusting your settings."
                });
            }

            // 9. Get full ingredient lists for all recipes with quantity/unit data
            var recipeIds = recipes.Recipes.Select(r => r.Id).ToList();
            var fullRecipes = await _spoonacularService.GetRecipesInformationBulkAsync(recipeIds);

            // Create structured recipe ingredient data for quantity-aware matching
            var recipeIngredientsList = new List<List<RecipeIngredient>>();

            // Populate Ingredients property on each RecipeCardViewModel
            foreach (var recipe in recipes.Recipes)
            {
                var fullRecipe = fullRecipes.FirstOrDefault(f => f.Id == recipe.Id);
                if (fullRecipe?.ExtendedIngredients != null)
                {
                    // Legacy name-only list for display
                    recipe.Ingredients = fullRecipe.ExtendedIngredients
                        .Select(i => i.Name)
                        .ToList();

                    // Populate macro nutrition data from Nutrition.Nutrients
                    if (fullRecipe.Nutrition?.Nutrients != null)
                    {
                        var proteinNutrient = fullRecipe.Nutrition.Nutrients.FirstOrDefault(n => n.Name == "Protein");
                        var carbsNutrient = fullRecipe.Nutrition.Nutrients.FirstOrDefault(n => n.Name == "Carbohydrates");
                        var fatNutrient = fullRecipe.Nutrition.Nutrients.FirstOrDefault(n => n.Name == "Fat");

                        recipe.Protein = proteinNutrient != null ? (int)proteinNutrient.Amount : 0;
                        recipe.Carbs = carbsNutrient != null ? (int)carbsNutrient.Amount : 0;
                        recipe.Fat = fatNutrient != null ? (int)fatNutrient.Amount : 0;
                    }

                    // Structured data with quantities for matching
                    var recipeIngredients = fullRecipe.ExtendedIngredients
                        .Select(i => new RecipeIngredient
                        {
                            Name = i.Name?.ToLower() ?? "",
                            Quantity = i.Amount,
                            Unit = i.Unit?.ToLower() ?? ""
                        })
                        .ToList();
                    recipeIngredientsList.Add(recipeIngredients);
                }
                else
                {
                    recipeIngredientsList.Add(new List<RecipeIngredient>());
                }
            }

            _logger.LogInformation($"Fetched {recipes.Recipes.Count} recipes from Spoonacular");

            // 10. Filter by missing ingredients with quantity checks (max 2 missing, 80% threshold)
            var filteredRecipes = _recommendationService.FilterByMissingIngredientsWithQuantities(
                recipes.Recipes,
                pantryIngredients,
                recipeIngredientsList,
                maxMissingIngredients: 2,
                threshold: 0.8
            );

            if (!filteredRecipes.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "No recipes found where you're missing 2 or fewer ingredients. Try adding more items to your pantry!"
                });
            }

            _logger.LogInformation($"After filtering: {filteredRecipes.Count} recipes with ≤2 missing ingredients");

            // 11. Check saved status for each recipe
            foreach (var recipe in filteredRecipes)
            {
                recipe.IsSaved = await _recipeSaveService.IsRecipeSavedAsync(user.Id, recipe.Id);
            }

            // 12. Return success response
            return Ok(new { success = true, recipes = filteredRecipes });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SmartRecipes");
            return Json(new
            {
                success = false,
                message = "An error occurred while loading recommendations. Please try again."
            });
        }
    }
    
    
    [HttpGet("MyMeals/GetRecipeDetails")]
    public async Task<IActionResult> GetRecipeDetails(int recipeId)
    {
        var fullRecipe = await _spoonacularService.GetRecipeDetailsAsync(recipeId);

        if (fullRecipe == null)
            return Json(new { success = false });
        
        var recipeVm = new RecipeDetailViewModel
        {
            Id = fullRecipe.Id,
            Title = fullRecipe.Title,
            Summary = fullRecipe.Summary,
            Image = fullRecipe.Image,
            ReadyInMinutes = fullRecipe.ReadyInMinutes,
            Servings = fullRecipe.Servings,
            Calories = fullRecipe.Calories,
            Protein = fullRecipe.Protein,
            Carbs = fullRecipe.Carbs,
            Fat = fullRecipe.Fat,
            SourceUrl = fullRecipe.SourceUrl,
            Instructions = fullRecipe.Instructions,
            Ingredients = fullRecipe.Ingredients?.Select(i => new IngredientViewModel
            {
                Name = i.Name,
                Amount = i.Amount.ToString(),
                Unit = i.Unit,
                Image = i.Image
            }).ToList() ?? new List<IngredientViewModel>(),


        };

        return Json(new { success = true, recipe = recipeVm });
    }


    
    
    
    
    
    
    
    
    
    
    
    
    
    
    

    // POST: MyMeals/Search
    [HttpPost]
    [AllowAnonymous]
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

    // GET: MyMeals/TestMealRecipes?mealType=breakfast
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> TestMealRecipes(string mealType)
    {
        if (string.IsNullOrEmpty(mealType))
            return Json(new { success = false, message = "Meal type is missing" });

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

    [HttpPost("MyMeals/LogMeal")]
    public async Task<IActionResult> LogMeal([FromBody] LogMealRequest request)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Json(new { success = false, message = "User not logged in" });

            // Validate input
            if (request.RecipeId <= 0 || string.IsNullOrEmpty(request.MealName))
                return Json(new { success = false, message = "Invalid meal data" });

            // Log the meal
            var meal = await _mealService.LogMealAsync(
                userId: user.Id,
                spoonacularRecipeId: request.RecipeId,
                mealName: request.MealName,
                mealType: request.MealType,
                calories: request.Calories,
                protein: request.Protein,
                carbs: request.Carbs,
                fat: request.Fat,
                servings: request.Servings,
                cookedAt: request.Date ?? DateTime.UtcNow
            );

            // Calculate updated daily totals
            var date = request.Date ?? DateTime.UtcNow;
            var (totalCalories, totalProtein, totalCarbs, totalFat) =
                await _mealService.GetDailyNutritionAsync(user.Id, date.Date);

            return Json(new
            {
                success = true,
                message = $"Logged {request.MealName}!",
                mealId = meal.Id,
                dailyTotals = new
                {
                    calories = totalCalories,
                    protein = totalProtein,
                    carbs = totalCarbs,
                    fat = totalFat
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging meal");
            return Json(new { success = false, message = "Failed to log meal" });
        }
    }

    [HttpPost("MyMeals/DeleteMeal")]
    public async Task<IActionResult> DeleteMeal([FromBody] DeleteMealRequest request)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Json(new { success = false, message = "User not logged in" });

            var deleted = await _mealService.DeleteMealAsync(request.MealId, user.Id);

            if (!deleted)
                return Json(new { success = false, message = "Meal not found" });

            // Calculate updated daily totals
            var date = request.Date ?? DateTime.UtcNow;
            var (totalCalories, totalProtein, totalCarbs, totalFat) =
                await _mealService.GetDailyNutritionAsync(user.Id, date.Date);

            return Json(new
            {
                success = true,
                message = "Meal removed",
                dailyTotals = new
                {
                    calories = totalCalories,
                    protein = totalProtein,
                    carbs = totalCarbs,
                    fat = totalFat
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting meal");
            return Json(new { success = false, message = "Failed to delete meal" });
        }
    }

    [HttpGet("MyMeals/GetDailyNutrition")]
    public async Task<IActionResult> GetDailyNutrition([FromQuery] DateTime? date)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Json(new { success = false, message = "User not logged in" });

            var targetDate = date ?? DateTime.UtcNow;
            var (calories, protein, carbs, fat) =
                await _mealService.GetDailyNutritionAsync(user.Id, targetDate.Date);

            return Json(new
            {
                success = true,
                date = targetDate.Date.ToString("yyyy-MM-dd"),
                calories = calories,
                protein = protein,
                carbs = carbs,
                fat = fat
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting daily nutrition");
            return Json(new { success = false, message = "Failed to get nutrition data" });
        }
    }
}

// Request DTOs
public class LogMealRequest
{
    public int RecipeId { get; set; }
    public string MealName { get; set; } = "";
    public string MealType { get; set; } = "";
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbs { get; set; }
    public decimal Fat { get; set; }
    public int Servings { get; set; } = 1;
    public DateTime? Date { get; set; }
}

public class DeleteMealRequest
{
    public int MealId { get; set; }
    public DateTime? Date { get; set; }
}
