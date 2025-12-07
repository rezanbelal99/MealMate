using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using mealmate.Data;

namespace mealmate.Models
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public int? CookTime { get; set; }

        [StringLength(50)]
        public string? Difficulty { get; set; }

        public string? Instructions { get; set; }

        public string? Ingredients { get; set; }

        public int? SpoonacularId { get; set; }

        // Cached nutrition data from Spoonacular
        public int? Calories { get; set; }
        public int? Protein { get; set; }
        public int? Carbs { get; set; }
        public int? Fat { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        public ICollection<SavedRecipe> SavedRecipes { get; set; } = new List<SavedRecipe>();
        public ICollection<Meal> Meals { get; set; } = new List<Meal>();
    }
}