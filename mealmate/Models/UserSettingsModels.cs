using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using mealmate.Data;

namespace mealmate.Models
{
    public class NutritionGoals
    {
        public int Id { get; set; }
        
        [Required]
        public string ApplicationUserId { get; set; } 
        
        public int DailyCalories { get; set; }
        
        public int Protein { get; set; }
        
        public int Carbs { get; set; }
        
        public int Fat { get; set; }
        
        // Navigation property
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; } // Changed from UserProfile
    }

    public class DietaryPreferences
    {
        public int Id { get; set; }
        
        [Required]
        public string ApplicationUserId { get; set; } // Changed from UserProfileId
        
        // Store as comma-separated string (converted in DbContext)
        public List<string> Preferences { get; set; } = new List<string>();
        
        // Navigation properties
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; } // Changed from UserProfile
        
        public ICollection<Allergy> Allergies { get; set; } = new List<Allergy>();
        public ICollection<DislikedIngredient> DislikedIngredients { get; set; } = new List<DislikedIngredient>();
    }

    public class Allergy
    {
        public int Id { get; set; }
        
        public int DietaryPreferencesId { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        // Navigation property
        [ForeignKey("DietaryPreferencesId")]
        public DietaryPreferences DietaryPreferences { get; set; }
    }

    public class DislikedIngredient
    {
        public int Id { get; set; }
        
        public int DietaryPreferencesId { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        // Navigation property
        [ForeignKey("DietaryPreferencesId")]
        public DietaryPreferences DietaryPreferences { get; set; }
    }
    
    
    
    
}