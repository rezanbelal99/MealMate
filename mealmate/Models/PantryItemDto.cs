using System.ComponentModel.DataAnnotations;

namespace mealmate.Models
{
    public class PantryItemDto
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public double Quantity { get; set; }

        [Required(ErrorMessage = "Unit is required")]
        public string Unit { get; set; }
        public PantryItemType Type { get; set; }
    }
}