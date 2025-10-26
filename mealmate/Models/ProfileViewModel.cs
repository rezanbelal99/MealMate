using System.Collections.Generic;

namespace mealmate.Models
{
    public class ProfileViewModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        
        public List<PantryItem> PantryItems { get; set; } = new();
        
    }
}