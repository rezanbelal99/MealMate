using mealmate.Models;
using Microsoft.AspNetCore.Identity;

namespace mealmate.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    // Existing properties
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public double Weight { get; set; }
    public double Height { get; set; }
    public string? Gender { get; set; }
    
    // New properties for settings page
    public string? ProfilePicture { get; set; } = "avatar1"; // Avatar selection
    public string? ActivityLevel { get; set; } = "Moderately Active";
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Computed property for full name
    public string FullName => $"{FirstName} {LastName}".Trim();
    
    // Navigation properties
    public NutritionGoals? NutritionGoals { get; set; }
    public DietaryPreferences? DietaryPreferences { get; set; }
}