using System;
using System.ComponentModel.DataAnnotations;
using mealmate.Data; // for ApplicationUser

namespace mealmate.Models
{
    
    
    public enum PantryItemType
    {
        Fridge,
        Pantry
    }
    public class PantryItem
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } 
        public ApplicationUser User { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Range(0, 100000)]
        public double Quantity { get; set; }

        [StringLength(20)]
        //public Unit Unit { get; set; }
        public string Unit { get; set; }
        
        public PantryItemType Type { get; set; } 

        public DateTime? ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
