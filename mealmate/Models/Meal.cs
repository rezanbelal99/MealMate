using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using mealmate.Data;

namespace mealmate.Models
{
    public class Meal
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int? RecipeId { get; set; }

        [Required]
        [StringLength(200)]
        public string MealName { get; set; }

        [StringLength(50)]
        public string? MealType { get; set; }

        public DateTime CookedAt { get; set; } = DateTime.UtcNow;

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Range(1, 5)]
        public int? Rating { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        [ForeignKey("RecipeId")]
        public Recipe? Recipe { get; set; }
    }
}