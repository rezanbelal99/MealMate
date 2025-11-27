using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using mealmate.Data;

namespace mealmate.Models
{
    public class SavedRecipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int? RecipeId { get; set; }

        public int? SpoonacularRecipeId { get; set; }

        [Required]
        [StringLength(200)]
        public string RecipeName { get; set; }

        [StringLength(500)]
        public string? RecipeImageUrl { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        public DateTime SavedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        [ForeignKey("RecipeId")]
        public Recipe? Recipe { get; set; }
    }
}