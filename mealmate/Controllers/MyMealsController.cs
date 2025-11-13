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

    public MyMealsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IPantryService pantryService,
        ISpoonacularService spoonacularService)
    {
        _context = context;
        _userManager = userManager;
        _pantryService = pantryService;
        _spoonacularService = spoonacularService;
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

        // 🔹 Debug / logging pantry items
        foreach (var item in stockItems)
        {
            Console.WriteLine($"Item: {item.Name}, Qty: {item.Quantity}, Unit: {item.Unit}, Type: {item.Type}");
        }

        // Allergy items
        var dietaryPrefs = await _context.DietaryPreferences
            .Include(d => d.Allergies)
            .FirstOrDefaultAsync(d => d.ApplicationUserId == user.Id);

        var allergyNames = dietaryPrefs?.Allergies
            .Select(a => a.Name)
            .ToList() ?? new List<string>();

        // 🔹 Debug allergies
        foreach (var allergy in allergyNames)
        {
            Console.WriteLine($"Allergy: {allergy}");
        }

        // SelectedPreferences
        var selectedPreferences = dietaryPrefs?.Preferences ?? new List<string>();

        // 🔹 Debug preferences
        foreach (var pref in selectedPreferences)
        {
            Console.WriteLine($"Preference: {pref}");
        }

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
