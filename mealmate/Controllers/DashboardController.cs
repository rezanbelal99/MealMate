using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mealmate.Data;
using mealmate.Models;
using mealmate.Models.ViewModels;
using mealmate.Services;
using mealmate.ViewModels;

namespace mealmate.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ISpoonacularService _spoonacularService;
        private readonly IRecipeSaveService _recipeSaveService;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            ISpoonacularService spoonacularService,
            IRecipeSaveService recipeSaveService,
            ILogger<DashboardController> logger)
        {
            _userManager = userManager;
            _context = context;
            _spoonacularService = spoonacularService;
            _recipeSaveService = recipeSaveService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }

            var userId = user.Id;
            var weekAgo = DateTime.UtcNow.AddDays(-7);

            // Get statistics
            var fridgeItemsCount = await _context.PantryItems
                .CountAsync(p => p.UserId == userId && p.Type == PantryItemType.Fridge);

            var pantryItemsCount = await _context.PantryItems
                .CountAsync(p => p.UserId == userId && p.Type == PantryItemType.Pantry);

            var savedRecipesCount = await _context.SavedRecipes
                .CountAsync(s => s.UserId == userId);

            var cookedThisWeek = await _context.Meals
                .CountAsync(m => m.UserId == userId && m.CookedAt >= weekAgo);

            // Get low stock items (quantity <= 5)
            var lowStockItemsData = await _context.PantryItems
                .Where(p => p.UserId == userId && p.Quantity <= 5)
                .OrderBy(p => p.Quantity)
                .Take(5)
                .ToListAsync();

            var lowStockItems = lowStockItemsData.Select(p => new LowStockItemViewModel
            {
                Name = p.Name,
                Icon = GetItemIcon(p.Name),
                Quantity = $"{p.Quantity} {p.Unit}",
                StockPercentage = (int)((p.Quantity / 10.0) * 100) // Assuming max of 10 for percentage calculation
            }).ToList();

            // Get user's ingredients for recipe recommendations
            var userIngredients = await _context.PantryItems
                .Where(p => p.UserId == userId)
                .Select(p => p.Name)
                .ToListAsync();

            // Get user's dietary preferences
            var dietaryPreferences = await _context.DietaryPreferences
                .Where(d => d.ApplicationUserId == userId)
                .FirstOrDefaultAsync();

            // Get recommended recipes based on user's ingredients and dietary preferences
            var recommendedRecipes = new List<mealmate.Models.ViewModels.RecipeCardViewModel>();
            try
            {
                var filters = new RecipeFilterViewModel
                {
                    IncludeIngredients = userIngredients.Take(3).ToList(), // Use top 3 ingredients
                    DietaryRestrictions = dietaryPreferences?.Preferences ?? new List<string>()
                };

                var recipesResult = await _spoonacularService.SearchRecipesAsync(filters, 0, 3);
                recommendedRecipes = recipesResult.Recipes.Select(r => new mealmate.Models.ViewModels.RecipeCardViewModel
                {
                    Id = r.Id,
                    Name = r.Title,
                    ImageUrl = r.Image,
                    CookTime = r.ReadyInMinutes,
                    Difficulty = r.Difficulty,
                    MatchPercentage = 85, // Default value, could be calculated based on ingredient matches
                    MissingIngredients = 1 // Default value, could be calculated
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching recommended recipes");
            }

            // Get latest saved recipes
            var latestSavedRecipes = new List<mealmate.ViewModels.RecipeCardViewModel>();
            try
            {
                var savedRecipes = await _recipeSaveService.GetLatestSavedRecipesAsync(userId, 6);
                latestSavedRecipes = savedRecipes.Select(sr => new mealmate.ViewModels.RecipeCardViewModel
                {
                    Id = sr.SpoonacularRecipeId ?? 0,
                    Title = sr.RecipeName,
                    Image = sr.RecipeImageUrl ?? "",
                    IsSaved = true,
                    ReadyInMinutes = 0, // Basic info from saved data
                    Servings = 0,
                    Calories = 0,
                    Difficulty = "Medium",
                    Summary = ""
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching latest saved recipes");
            }

            var viewModel = new DashboardViewModel
            {
                UserFirstName = user.FirstName ?? "User",
                UserInitials = GetInitials(user.FirstName, user.LastName),
                ProfilePicture = user.ProfilePicture ?? "avatar1",
                FridgeItemsCount = fridgeItemsCount,
                PantryItemsCount = pantryItemsCount,
                SavedRecipesCount = savedRecipesCount,
                CookedThisWeek = cookedThisWeek,
                RecommendedRecipes = recommendedRecipes,
                LowStockItems = lowStockItems,
                LatestSavedRecipes = latestSavedRecipes
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> SearchRecipes(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            {
                return Json(new { recipes = new List<object>() });
            }

            try
            {
                var filters = new RecipeFilterViewModel
                {
                    SearchQuery = query
                };

                var result = await _spoonacularService.SearchRecipesAsync(filters, 0, 5);

                var recipes = result.Recipes.Select(r => new
                {
                    id = r.Id,
                    title = r.Title,
                    image = r.Image,
                    readyInMinutes = r.ReadyInMinutes,
                    calories = r.Calories
                }).ToList();

                return Json(new { recipes });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching recipes");
                return Json(new { recipes = new List<object>() });
            }
        }

        private string GetInitials(string? firstName, string? lastName)
        {
            var first = !string.IsNullOrEmpty(firstName) ? firstName[0].ToString() : "";
            var last = !string.IsNullOrEmpty(lastName) ? lastName[0].ToString() : "";
            return (first + last).ToUpper();
        }

        private string GetItemIcon(string itemName)
        {
            var name = itemName.ToLower();
            return name switch
            {
                string n when n.Contains("milk") => "🥛",
                string n when n.Contains("egg") => "🥚",
                string n when n.Contains("rice") => "🍚",
                string n when n.Contains("bread") => "🍞",
                string n when n.Contains("cheese") => "🧀",
                string n when n.Contains("butter") => "🧈",
                string n when n.Contains("chicken") => "🍗",
                string n when n.Contains("meat") => "🍖",
                string n when n.Contains("fish") => "🐟",
                string n when n.Contains("carrot") => "🥕",
                string n when n.Contains("tomato") => "🍅",
                string n when n.Contains("potato") => "🥔",
                string n when n.Contains("onion") => "🧅",
                string n when n.Contains("pepper") => "🌶️",
                string n when n.Contains("apple") => "🍎",
                string n when n.Contains("banana") => "🍌",
                string n when n.Contains("orange") => "🍊",
                string n when n.Contains("lemon") => "🍋",
                string n when n.Contains("pasta") => "🍝",
                string n when n.Contains("oil") => "🫗",
                string n when n.Contains("salt") => "🧂",
                _ => "🥫" // Default icon for unmatched items
            };
        }
/*
        // TODO: Replace with actual database queries
        private List<RecipeCardViewModel> GetSampleRecipes()
        {
            return new List<RecipeCardViewModel>
            {
                new RecipeCardViewModel
                {
                    Name = "Creamy Pasta Carbonara",
                    ImageUrl = "https://images.unsplash.com/photo-1612874742237-6526221588e3?w=400",
                    CookTime = 25,
                    Difficulty = "Medium",
                    MatchPercentage = 85,
                    MissingIngredients = 1
                },
                new RecipeCardViewModel
                {
                    Name = "Chicken Stir Fry",
                    ImageUrl = "https://images.unsplash.com/photo-1603133872878-684f208fb84b?w=400",
                    CookTime = 20,
                    Difficulty = "Easy",
                    MatchPercentage = 100,
                    MissingIngredients = 0
                },
                new RecipeCardViewModel
                {
                    Name = "Vegetable Curry",
                    ImageUrl = "https://images.unsplash.com/photo-1585937421612-70a008356fbe?w=400",
                    CookTime = 35,
                    Difficulty = "Medium",
                    MatchPercentage = 85,
                    MissingIngredients = 2
                }
            };
        }

        private List<LowStockItemViewModel> GetSampleLowStockItems()
        {
            return new List<LowStockItemViewModel>
            {
                new LowStockItemViewModel { Name = "Milk", Icon = "🥛", Quantity = "0.5 liters", StockPercentage = 30 },
                new LowStockItemViewModel { Name = "Eggs", Icon = "🥚", Quantity = "2 pieces", StockPercentage = 20 },
                new LowStockItemViewModel { Name = "Rice", Icon = "🍚", Quantity = "200 grams", StockPercentage = 25 }
            };
        }

    */
    }
}