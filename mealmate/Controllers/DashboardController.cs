using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using mealmate.Data;
using mealmate.Models.ViewModels;

namespace mealmate.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public DashboardController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            
            var viewModel = new DashboardViewModel
            {
                UserFirstName = user.FirstName ?? "User",
                UserInitials = GetInitials(user.FirstName, user.LastName),
                ProfilePicture = user.ProfilePicture ?? "avatar1"
            };

            return View(viewModel);
        }

        private string GetInitials(string? firstName, string? lastName)
        {
            var first = !string.IsNullOrEmpty(firstName) ? firstName[0].ToString() : "";
            var last = !string.IsNullOrEmpty(lastName) ? lastName[0].ToString() : "";
            return (first + last).ToUpper();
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

        private List<TrendingRecipeViewModel> GetSampleTrendingRecipes()
        {
            return new List<TrendingRecipeViewModel>
            {
                new TrendingRecipeViewModel { Name = "Avocado Toast", PopularityCount = "2.3k" },
                new TrendingRecipeViewModel { Name = "Smoothie Bowl", PopularityCount = "1.8k" },
                new TrendingRecipeViewModel { Name = "Grilled Cheese", PopularityCount = "1.5k" },
                new TrendingRecipeViewModel { Name = "Caesar Salad", PopularityCount = "1.2k" }
            };
        }

    */
    }
}