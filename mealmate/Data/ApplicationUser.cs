using Microsoft.AspNetCore.Identity;
namespace mealmate.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public double Weight { get; set; }
    
    public double Height { get; set; }
    
    public string? Gender { get; set; }
    
    
}
