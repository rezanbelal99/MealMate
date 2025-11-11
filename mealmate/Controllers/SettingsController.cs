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
            if (user == null)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Login", "Account");
            }

            user = await _userManager.Users
                .Include(u => u.NutritionGoals)
                .Include(u => u.DietaryPreferences).ThenInclude(d => d.Allergies)
                .Include(u => u.DietaryPreferences).ThenInclude(d => d.DislikedIngredients)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            var created = false;

            if (user!.NutritionGoals == null)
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
                created = true;
            }

            if (user.DietaryPreferences == null)
            {
                user.DietaryPreferences = new DietaryPreferences
                {
                    ApplicationUserId = user.Id,
                    Preferences = new List<string>()
                };
                _context.DietaryPreferences.Add(user.DietaryPreferences);
                created = true;
            }

            if (created) await _context.SaveChangesAsync();

            var vm = new SettingsViewModel
            {
                PersonalInfo = new PersonalInfoViewModel
                {
                    FullName = user.FirstName + " " + user.LastName,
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

            return View(vm);
        }

        // POST: Settings/UpdatePersonalInfo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePersonalInfo([Bind(Prefix = "PersonalInfo")] PersonalInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please check your input and try again.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Login", "Account");
            }

            var emailInput = (model.Email ?? string.Empty).Trim().ToLowerInvariant();
            var fullName = (model.FullName ?? string.Empty).Trim();
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var firstName = parts.Length > 0 ? parts[0] : string.Empty;
            var lastName  = parts.Length > 1 ? string.Join(' ', parts.Skip(1)) : string.Empty;

            // Set default avatar if not selected
            if (string.IsNullOrWhiteSpace(model.ProfilePicture))
            {
                model.ProfilePicture = user.ProfilePicture ?? "avatar1";
            }

            if (!IsValidAvatar(model.ProfilePicture))
            {
                TempData["Error"] = "Invalid profile picture.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.Equals(emailInput, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                var emailResult = await _userManager.SetEmailAsync(user, emailInput);
                if (!emailResult.Succeeded)
                {
                    TempData["Error"] = string.Join(" ", emailResult.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Index));
                }
            }

            if (!string.Equals(user.UserName, emailInput, StringComparison.OrdinalIgnoreCase))
            {
                var usernameResult = await _userManager.SetUserNameAsync(user, emailInput);
                if (!usernameResult.Succeeded)
                {
                    TempData["Error"] = string.Join(" ", usernameResult.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Index));
                }
            }

            user.FirstName      = firstName;
            user.LastName       = lastName;
            user.ProfilePicture = model.ProfilePicture;
            user.Gender         = model.Gender;
            user.UpdatedAt      = DateTime.UtcNow;

            if (model.DateOfBirth.HasValue)
            {
                var dob = model.DateOfBirth.Value.Date;
                user.BirthDate = DateTime.SpecifyKind(dob, DateTimeKind.Utc);
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                TempData["Error"] = string.Join(" ", updateResult.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Personal information updated.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Settings/CalculateCalories
        [HttpPost]
        public async Task<IActionResult> CalculateCalories([FromBody] PhysicalStatsViewModel stats)
        {
            if (stats == null || stats.Weight <= 0 || stats.Height <= 0)
                return BadRequest(new { error = "Invalid physical stats" });

            var user = await _userManager.GetUserAsync(User);

            int age = 30;
            if (user?.BirthDate != null)
            {
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var dob   = DateOnly.FromDateTime(user.BirthDate.Value.Date);
                age = Math.Max(0, today.Year - dob.Year - (today.DayOfYear < dob.DayOfYear ? 1 : 0));
            }

            var isMale = string.Equals(stats.Gender, "male", StringComparison.OrdinalIgnoreCase);

            double bmr = isMale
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

        // POST: Settings/UpdateNutritionGoals   // restored; expects prefixes in form names
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateNutritionGoals(
            [Bind(Prefix = "PhysicalStats")] PhysicalStatsViewModel physicalStats,
            [Bind(Prefix = "NutritionGoals")] NutritionGoalsViewModel nutritionGoals)
        {
            var user = await _userManager.Users
                .Include(u => u.NutritionGoals)
                .FirstOrDefaultAsync(u => u.Id == _userManager.GetUserId(User));

            if (user == null)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Login", "Account");
            }

            user.Weight        = physicalStats.Weight;
            user.Height        = physicalStats.Height;
            user.ActivityLevel = physicalStats.ActivityLevel;
            user.UpdatedAt     = DateTime.UtcNow;

            if (user.NutritionGoals == null)
            {
                user.NutritionGoals = new NutritionGoals { ApplicationUserId = user.Id };
                _context.NutritionGoals.Add(user.NutritionGoals);
            }

            user.NutritionGoals.DailyCalories = nutritionGoals.DailyCalories;
            user.NutritionGoals.Protein       = nutritionGoals.Protein;
            user.NutritionGoals.Carbs         = nutritionGoals.Carbs;
            user.NutritionGoals.Fat           = nutritionGoals.Fat;

            // Save all changes in a single transaction through the DbContext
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

            if (user == null)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Login", "Account");
            }

            if (user.DietaryPreferences == null)
            {
                user.DietaryPreferences = new DietaryPreferences
                {
                    ApplicationUserId = user.Id,
                    Preferences = model.SelectedPreferences ?? new List<string>()
                };
                _context.DietaryPreferences.Add(user.DietaryPreferences);
            }
            else
            {
                user.DietaryPreferences.Preferences = model.SelectedPreferences ?? new List<string>();
                // Explicitly mark as modified to ensure EF Core tracks the changes
                _context.Entry(user.DietaryPreferences).State = EntityState.Modified;
            }

            var existingAllergies = user.DietaryPreferences.Allergies?.ToList() ?? new List<Allergy>();
            if (existingAllergies.Count > 0) _context.Allergies.RemoveRange(existingAllergies);

            if (model.Allergies != null && model.Allergies.Any())
            {
                foreach (var name in model.Allergies.Where(a => !string.IsNullOrWhiteSpace(a)))
                {
                    user.DietaryPreferences.Allergies ??= new List<Allergy>();
                    user.DietaryPreferences.Allergies.Add(new Allergy { Name = name.Trim() });
                }
            }

            var existingDislikes = user.DietaryPreferences.DislikedIngredients?.ToList() ?? new List<DislikedIngredient>();
            if (existingDislikes.Count > 0) _context.DislikedIngredients.RemoveRange(existingDislikes);

            if (model.DislikedIngredients != null && model.DislikedIngredients.Any())
            {
                foreach (var ing in model.DislikedIngredients.Where(i => !string.IsNullOrWhiteSpace(i)))
                {
                    user.DietaryPreferences.DislikedIngredients ??= new List<DislikedIngredient>();
                    user.DietaryPreferences.DislikedIngredients.Add(new DislikedIngredient { Name = ing.Trim() });
                }
            }

            user.UpdatedAt = DateTime.UtcNow;

            // Save all changes in a single transaction through the DbContext
            await _context.SaveChangesAsync();

            TempData["Success"] = "Dietary preferences updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Server-side avatar allow-list (keys, not filenames)
        private bool IsValidAvatar(string? value)
        {
            var allowed = new[] { "avatar1","avatar2","avatar3","avatar4","avatar5","avatar6","avatar7","avatar8" };
            return !string.IsNullOrWhiteSpace(value) && allowed.Contains(value, StringComparer.OrdinalIgnoreCase);
        }
        
        //Setting/Security
        [HttpPost ("Settings")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Current password is incorrect.";
                return RedirectToAction("Index", new { tab = "security" });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Index", new { tab = "security" });
            }
            var passwordCheck = await _userManager.CheckPasswordAsync(user, model.CurrentPassword);
            if (!passwordCheck)
            {
                ModelState.AddModelError("ChangePasswordModel.CurrentPassword", "Current password is incorrect.");
                return View("Index", new SettingsViewModel { ChangePasswordModel = model});
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["Success"] = "Password updated successfully!";
            }
            else
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            }

            return RedirectToAction("Index", new { tab = "security" });
        }
        
        //Danger Zone
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAccount()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Index", new { tab = "security" });
            }

            var pantryItems = _context.PantryItems.Where(p => p.UserId == user.Id);
            _context.PantryItems.RemoveRange(pantryItems);

            /*var recipes = _context.Recipes.Where(r => r.UserId == user.Id);
            _context.Recipes.RemoveRange(recipes);*/

            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                await _signInManager.SignOutAsync();
                TempData["Success"] = "Your account and all data have been deleted.";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
                return RedirectToAction("Index", new { tab = "security" });
            }
        }
    }
    
    }
    

