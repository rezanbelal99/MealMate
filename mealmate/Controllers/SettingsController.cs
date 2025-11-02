using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mealmate.Data;
using mealmate.Models;
using mealmate.ViewModels;

namespace mealmate.Controllers
{
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager; 

        public SettingsController(ApplicationDbContext context,
                                  UserManager<ApplicationUser> userManager,
                                  SignInManager<ApplicationUser> signInManager) 
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager; 
        }

        // GET: Settings
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user != null)
            {
                user = await _userManager.Users
                    .Include(u => u.NutritionGoals)
                    .Include(u => u.DietaryPreferences).ThenInclude(d => d.Allergies)
                    .Include(u => u.DietaryPreferences).ThenInclude(d => d.DislikedIngredients)
                    .FirstOrDefaultAsync(u => u.Id == user.Id);
            }

            if (user == null) return NotFound();

            if (user.NutritionGoals == null)
            {
                user.NutritionGoals = new NutritionGoals
                {
                    ApplicationUserId = user.Id,
                    DailyCalories = 2000,
                    Protein = 150,
                    Carbs = 250,
                    Fat = 65
                };
                _context.NutritionGoals.Add(user.NutritionGoals);
                await _context.SaveChangesAsync();
            }

            if (user.DietaryPreferences == null)
            {
                user.DietaryPreferences = new DietaryPreferences
                {
                    ApplicationUserId = user.Id
                };
                _context.DietaryPreferences.Add(user.DietaryPreferences);
                await _context.SaveChangesAsync();
            }

            var viewModel = new SettingsViewModel
            {
                PersonalInfo = new PersonalInfoViewModel
                {
                    FullName = user.FullName,
                    Email = user.Email,
                    DateOfBirth = user.BirthDate,
                    Gender = user.Gender,
                    ProfilePicture = user.ProfilePicture
                },
                PhysicalStats = new PhysicalStatsViewModel
                {
                    Weight = user.Weight,
                    Height = user.Height,
                    ActivityLevel = user.ActivityLevel,
                    Gender = user.Gender
                },
                NutritionGoals = new NutritionGoalsViewModel
                {
                    DailyCalories = user.NutritionGoals?.DailyCalories ?? 2000,
                    Protein = user.NutritionGoals?.Protein ?? 150,
                    Carbs = user.NutritionGoals?.Carbs ?? 250,
                    Fat = user.NutritionGoals?.Fat ?? 65
                },
                DietaryPrefs = new DietaryPreferencesViewModel
                {
                    SelectedPreferences = user.DietaryPreferences?.Preferences ?? new List<string>(),
                    Allergies = user.DietaryPreferences?.Allergies?.Select(a => a.Name).ToList() ?? new List<string>(),
                    DislikedIngredients = user.DietaryPreferences?.DislikedIngredients?.Select(d => d.Name).ToList() ?? new List<string>()
                }
            };

            return View(viewModel);
        }

        // POST: Settings/UpdatePersonalInfo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePersonalInfo(PersonalInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please check your input and try again.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Split full name into first and last name
            var nameParts = (model.FullName ?? string.Empty).Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            user.FirstName = nameParts.Length > 0 ? nameParts[0] : string.Empty;
            user.LastName  = nameParts.Length > 1 ? nameParts[1] : string.Empty;

            // Identity-managed fields must use dedicated setters
            var emailResult    = await _userManager.SetEmailAsync(user, model.Email);
            var usernameResult = await _userManager.SetUserNameAsync(user, model.Email);

            // Custom fields
            user.BirthDate      = model.DateOfBirth;
            user.Gender         = model.Gender;
            user.ProfilePicture = model.ProfilePicture; // value from hidden input set by avatar modal
            user.UpdatedAt      = DateTime.UtcNow;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!emailResult.Succeeded || !usernameResult.Succeeded || !updateResult.Succeeded)
            {
                var errors = emailResult.Errors
                    .Concat(usernameResult.Errors)
                    .Concat(updateResult.Errors)
                    .Select(e => e.Description);

                TempData["Error"] = string.Join(" ", errors);
                return RedirectToAction(nameof(Index));
            }

            // Refresh auth cookie so UI reflects changes immediately (e.g., username/email)
            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] = "Personal information updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Settings/CalculateCalories
        [HttpPost]
        public IActionResult CalculateCalories([FromBody] PhysicalStatsViewModel stats)
        {
            if (stats == null || stats.Weight <= 0 || stats.Height <= 0)
                return BadRequest(new { error = "Invalid physical stats" });

            int age = stats.Age > 0 ? stats.Age : 30;

            double bmr = (stats.Gender?.ToLower() == "male")
                ? (10 * stats.Weight) + (6.25 * stats.Height) - (5 * age) + 5
                : (10 * stats.Weight) + (6.25 * stats.Height) - (5 * age) - 161;

            double activityMultiplier = stats.ActivityLevel switch
            {
                "Sedentary"         => 1.2,
                "Lightly Active"    => 1.375,
                "Moderately Active" => 1.55,
                "Very Active"       => 1.725,
                "Extra Active"      => 1.9,
                _                   => 1.55
            };

            int dailyCalories = (int)Math.Round(bmr * activityMultiplier);
            int protein = (int)Math.Round((dailyCalories * 0.30) / 4);
            int carbs   = (int)Math.Round((dailyCalories * 0.40) / 4);
            int fat     = (int)Math.Round((dailyCalories * 0.30) / 9);

            return Json(new { dailyCalories, protein, carbs, fat });
        }

        // POST: Settings/UpdateNutritionGoals
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateNutritionGoals(PhysicalStatsViewModel physicalStats, NutritionGoalsViewModel nutritionGoals)
        {
            var user = await _userManager.Users
                .Include(u => u.NutritionGoals)
                .FirstOrDefaultAsync(u => u.Id == _userManager.GetUserId(User));

            if (user == null) return NotFound();

            user.Weight        = physicalStats.Weight;
            user.Height        = physicalStats.Height;
            user.ActivityLevel = physicalStats.ActivityLevel;
            user.UpdatedAt     = DateTime.UtcNow;

            if (user.NutritionGoals == null)
            {
                user.NutritionGoals = new NutritionGoals
                {
                    ApplicationUserId = user.Id,
                    DailyCalories = nutritionGoals.DailyCalories,
                    Protein = nutritionGoals.Protein,
                    Carbs = nutritionGoals.Carbs,
                    Fat = nutritionGoals.Fat
                };
                _context.NutritionGoals.Add(user.NutritionGoals);
            }
            else
            {
                user.NutritionGoals.DailyCalories = nutritionGoals.DailyCalories;
                user.NutritionGoals.Protein       = nutritionGoals.Protein;
                user.NutritionGoals.Carbs         = nutritionGoals.Carbs;
                user.NutritionGoals.Fat           = nutritionGoals.Fat;
            }

            await _userManager.UpdateAsync(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Nutrition goals updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Settings/UpdateDietaryPreferences
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDietaryPreferences(DietaryPreferencesViewModel model)
        {
            var user = await _userManager.Users
                .Include(u => u.DietaryPreferences).ThenInclude(d => d.Allergies)
                .Include(u => u.DietaryPreferences).ThenInclude(d => d.DislikedIngredients)
                .FirstOrDefaultAsync(u => u.Id == _userManager.GetUserId(User));

            if (user == null) return NotFound();

            if (user.DietaryPreferences == null)
            {
                user.DietaryPreferences = new DietaryPreferences
                {
                    ApplicationUserId = user.Id,
                    Preferences = model.SelectedPreferences ?? new List<string>()
                };
                _context.DietaryPreferences.Add(user.DietaryPreferences);
                await _context.SaveChangesAsync();
            }
            else
            {
                user.DietaryPreferences.Preferences = model.SelectedPreferences ?? new List<string>();
            }

            var existingAllergies = user.DietaryPreferences.Allergies?.ToList() ?? new List<Allergy>();
            foreach (var allergy in existingAllergies)
                _context.Allergies.Remove(allergy);

            if (model.Allergies != null && model.Allergies.Any())
            {
                foreach (var allergyName in model.Allergies.Where(a => !string.IsNullOrWhiteSpace(a)))
                {
                    _context.Allergies.Add(new Allergy
                    {
                        Name = allergyName.Trim(),
                        DietaryPreferencesId = user.DietaryPreferences.Id
                    });
                }
            }

            var existingDislikes = user.DietaryPreferences.DislikedIngredients?.ToList() ?? new List<DislikedIngredient>();
            foreach (var dislike in existingDislikes)
                _context.DislikedIngredients.Remove(dislike);

            if (model.DislikedIngredients != null && model.DislikedIngredients.Any())
            {
                foreach (var ingredientName in model.DislikedIngredients.Where(i => !string.IsNullOrWhiteSpace(i)))
                {
                    _context.DislikedIngredients.Add(new DislikedIngredient
                    {
                        Name = ingredientName.Trim(),
                        DietaryPreferencesId = user.DietaryPreferences.Id
                    });
                }
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Dietary preferences updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
