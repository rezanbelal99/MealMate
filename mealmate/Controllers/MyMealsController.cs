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
    private ILogger<MyMealsController> _logger;

    public MyMealsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IPantryService pantryService,
        ISpoonacularService spoonacularService,
        ILogger<MyMealsController> logger)
    {
        _context = context;
        _userManager = userManager;
        _pantryService = pantryService;
        _spoonacularService = spoonacularService;
        _logger = logger;
    }

    // GET: MyMeals
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Account");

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
        
        // Simulated current intake
        var currentCalories = 1420;
        var currentProtein = 85;
        var currentCarbs = 140;
        var currentFat = 45;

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
            }
        };

        return View(viewModel);
    }

    
    [HttpPost("MyMeals/SmartRecipes")]
    [AllowAnonymous]
    public async Task<IActionResult> SmartRecipes([FromQuery] string mealType)
    {

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false, message = "User not logged in" });

        var pantryItems = await _pantryService.GetItemsByUserAndTypeAsync(user.Id, PantryItemType.Pantry);
        var fridgeItems = await _pantryService.GetItemsByUserAndTypeAsync(user.Id, PantryItemType.Fridge);
        var stockItems = pantryItems.Concat(fridgeItems).Select(i => i.Name).ToList();

        var dietaryPrefs = await _context.DietaryPreferences
            .Include(d => d.Allergies)
            .FirstOrDefaultAsync(d => d.ApplicationUserId == user.Id);

        var allergies = dietaryPrefs?.Allergies.Select(a => a.Name).ToList() ?? new List<string>();
        var preferences = dietaryPrefs?.Preferences ?? new List<string>();
        
        stockItems = stockItems.Select(i => i.ToLower()).ToList();
        allergies = allergies.Select(a => a.ToLower()).ToList();
        preferences = preferences.Select(p => p.ToLower()).ToList();
        
        // Opprett filter
        var filters = new RecipeFilterViewModel
        {
            IncludeIngredients = new List<string>(), //stockItems,
            ExcludeIngredients = allergies,
            DietaryRestrictions = preferences,
            MealType = mealType?.ToLower()
            
        };
        Console.WriteLine("Calling Spoonacular with mealType: " + filters.MealType);
        

        // Kall SpoonacularService
        var recipes = await _spoonacularService.SearchRecipesAsync(filters, 0, 25);
        
        var recipeIds = recipes.Recipes.Select(r => r.Id).ToList();
        var fullRecipes = await _spoonacularService.GetRecipesInformationBulkAsync(recipeIds);

        // Oppdater Ingredients i originallisten
        foreach (var r in recipes.Recipes)
        {
            var fullRecipe = fullRecipes.FirstOrDefault(f => f.Id == r.Id);
            if (fullRecipe != null && fullRecipe.ExtendedIngredients != null)
            {
                r.Ingredients =fullRecipe.ExtendedIngredients
                    .Select(i => i.Name) // henter bare navnet som string
                    .ToList();
            }
        }
        
        Console.WriteLine("Fetched " + recipes.Recipes.Count + " recipes from Spoonacular (SmartSearch)");
        foreach (var r in recipes.Recipes)
        {
            Console.WriteLine($"Recipe: {r.Title}");
            Console.WriteLine("Ingredients from Spoonacular: " + string.Join(", ", r.Ingredients));
        }
        
        
        foreach (var r in recipes.Recipes)
        {
            int matchCount = 0;
            foreach (var ingredient in r.Ingredients)
            {
                // Gjør begge strenger lowercase og fjern ekstra mellomrom
                bool matched = stockItems.Any(s => ingredient.Trim().ToLower().Contains(s.Trim().ToLower()));
                if (matched) matchCount++;

                Console.WriteLine($"Checking ingredient '{ingredient}' against stockItems: Matched={matched}");
            }

            r.IngredientMatchPercentage = r.Ingredients.Count > 0
                ? (double)matchCount / r.Ingredients.Count * 100
                : 0;

            Console.WriteLine($"Recipe: {r.Title}, Match: {r.IngredientMatchPercentage}%");
        }
        
        double minMatchPercent = 30; 
        var filteredRecipes = recipes.Recipes
            .Where(r => r.IngredientMatchPercentage >= minMatchPercent)
            .OrderByDescending(r => r.IngredientMatchPercentage)
            .ToList();
        
        if (!filteredRecipes.Any())
        {
            Console.WriteLine("No recipes found with at least " + minMatchPercent + "% match. Showing top recipes anyway.");
            filteredRecipes = recipes.Recipes
                .OrderByDescending(r => r.IngredientMatchPercentage)
                .Take(10)
                .ToList();
        }
        
        return Ok(new { success = true, recipes = filteredRecipes });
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
            Calories = fullRecipe.Calories,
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
}
