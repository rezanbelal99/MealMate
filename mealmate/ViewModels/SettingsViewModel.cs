using System.ComponentModel.DataAnnotations;

namespace mealmate.ViewModels
{
    
    public class SettingsViewModel
    {
        public PersonalInfoViewModel PersonalInfo { get; set; } = new PersonalInfoViewModel();
        public PhysicalStatsViewModel PhysicalStats { get; set; } = new PhysicalStatsViewModel();
        public NutritionGoalsViewModel NutritionGoals { get; set; } = new NutritionGoalsViewModel();
        public DietaryPreferencesViewModel DietaryPrefs { get; set; } = new DietaryPreferencesViewModel();
        public ChangePasswordViewModel ChangePasswordModel { get; set; } = new ChangePasswordViewModel();

    }

    public class PersonalInfoViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Display(Name = "Profile Picture")]
        public string ProfilePicture { get; set; }
    }

    public class PhysicalStatsViewModel
    {
        [Required(ErrorMessage = "Weight is required")]
        [Range(20, 300, ErrorMessage = "Weight must be between 20 and 300 kg")]
        [Display(Name = "Weight (kg)")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Height is required")]
        [Range(50, 250, ErrorMessage = "Height must be between 50 and 250 cm")]
        [Display(Name = "Height (cm)")]
        public double Height { get; set; }

        [Display(Name = "Activity Level")]
        public string ActivityLevel { get; set; }

        public string Gender { get; set; }

        // Age will be calculated from DateOfBirth
        public int Age { get; set; }
    }

    public class NutritionGoalsViewModel
    {
        [Required(ErrorMessage = "Daily calories is required")]
        [Range(1000, 5000, ErrorMessage = "Daily calories must be between 1000 and 5000")]
        [Display(Name = "Daily Calories")]
        public int DailyCalories { get; set; }

        [Required(ErrorMessage = "Protein goal is required")]
        [Range(0, 500, ErrorMessage = "Protein must be between 0 and 500g")]
        [Display(Name = "Protein (g)")]
        public int Protein { get; set; }

        [Required(ErrorMessage = "Carbs goal is required")]
        [Range(0, 800, ErrorMessage = "Carbs must be between 0 and 800g")]
        [Display(Name = "Carbs (g)")]
        public int Carbs { get; set; }

        [Required(ErrorMessage = "Fat goal is required")]
        [Range(0, 300, ErrorMessage = "Fat must be between 0 and 300g")]
        [Display(Name = "Fat (g)")]
        public int Fat { get; set; }
    }

    public class DietaryPreferencesViewModel
    {
        public List<string> SelectedPreferences { get; set; } = new List<string>();
        public List<string> Allergies { get; set; } = new List<string>();
        public List<string> DislikedIngredients { get; set; } = new List<string>();
    }
    
    public class ChangePasswordViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current Password")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
        
        
    }
    
    
}