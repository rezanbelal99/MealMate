using System.ComponentModel.DataAnnotations;

namespace mealmate.Models
{
    public class PantryItemDto
    {
        [Required]
        public string Name { get; set; }

        public double Quantity { get; set; }

        public string Unit { get; set; }
        
    }
}