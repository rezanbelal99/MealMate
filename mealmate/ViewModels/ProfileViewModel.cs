using System.Collections.Generic;

namespace mealmate.Models
{
    public class ProfileViewModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfilePicture { get; set; }


        public int? ExistingItemId { get; set; }
        public string ExistingItemName { get; set; }
        public string ExistingItemUnit { get; set; } 
        public double ExistingItemQuantity { get; set; }
        public double QuantityToAdd { get; set; }
        
        public List<PantryItem> PantryItems { get; set; } = new();
        public List<PantryItem> FridgeItems { get; set; } = new();
        public PantryItemDto NewItem { get; set; } = new();
        
    }
}