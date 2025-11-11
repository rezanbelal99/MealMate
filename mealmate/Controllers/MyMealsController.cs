using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using mealmate.Data;
using mealmate.Models;
using mealmate.Services;
using mealmate.ViewModels;

namespace mealmate.Controllers
{
    public class MyMealsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPantryService _pantryService;

        public MyMealsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IPantryService pantryService)
        {
            _context = context;
            _userManager = userManager;
            _pantryService = pantryService;
        }

        public async Task<IActionResult> Index()
        {
           
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

           
            var goals = await _context.NutritionGoals
                .FirstOrDefaultAsync(n => n.ApplicationUserId == user.Id);

            
            if (goals == null)
            {
                goals = new NutritionGoals
                {
                    DailyCalories = 2000,
                    Protein = 150,
                    Carbs = 200,
                    Fat = 70
                };
            }
            
            //Pantry/Fridge items 
            var pantryItems = await _pantryService.GetItemsByUserAndTypeAsync(user.Id, PantryItemType.Pantry);
            var fridgeItems = await _pantryService.GetItemsByUserAndTypeAsync(user.Id, PantryItemType.Fridge);
            var stockItems = pantryItems.Concat(fridgeItems)
                .Select(p => new StockItemViewModel
                {
                    Name = p.Name,
                    Quantity = p.Quantity,
                    Type = p.Type.ToString(),
                    Unit =  p.Unit,
                }).ToList();
            
            
            // Debug / logging
            foreach(var item in stockItems)
            {
                Console.WriteLine($"Item: {item.Name}, Qty: {item.Quantity}, Unit: {item.Unit}, Type: {item.Type}");
            }
            
            
            //Allergy items
            var dietaryPrefs = await _context.DietaryPreferences
                .Include(d => d.Allergies)
                .FirstOrDefaultAsync(d => d.ApplicationUserId == user.Id);

            var allergyNames = dietaryPrefs?.Allergies
                .Select(a => a.Name)
                .ToList() ?? new List<string>();
            
            //Debug
            foreach (var allergy in allergyNames)
            {
                Console.WriteLine($"Allergy: {allergy}");
            }
            
            
            //SelectedPrefernces item
            var selectedPreferences = dietaryPrefs?.Preferences ?? new List<string>();
            
            //Debug
            foreach (var pref in selectedPreferences)
            {
                Console.WriteLine($"Preference: {pref}");
            }
            
            // Hent inntak for i dag (simulert for nå)
            // Senere kan du hente fra MealEntries tabellen:
            // var todayMeals = await _context.MealEntries
            //     .Where(m => m.UserId == user.Id && m.Date == DateTime.Today)
            //     .ToListAsync();
            // var currentCalories = todayMeals.Sum(m => m.Calories);
            // var currentProtein = todayMeals.Sum(m => m.Protein);
            // ...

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
                    Allergies = allergyNames,
                }
            };
            return View(viewModel);
        }
    }
}