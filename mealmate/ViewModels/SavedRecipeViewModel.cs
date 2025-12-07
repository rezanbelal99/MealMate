using System.ComponentModel.DataAnnotations;

namespace mealmate.ViewModels
{
    public class SaveRecipeRequest
    {
        [Required]
        public int SpoonacularRecipeId { get; set; }

        [Required]
        [StringLength(200)]
        public string RecipeName { get; set; } = string.Empty;

        [StringLength(500)]
        public string RecipeImageUrl { get; set; } = string.Empty;
    }

    public class UnsaveRecipeRequest
    {
        [Required]
        public int SpoonacularRecipeId { get; set; }
    }

    public class SavedRecipesViewModel
    {
        public List<RecipeCardViewModel> SavedRecipes { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
