using System.ComponentModel.DataAnnotations;

namespace mealmate.ViewModels
{
    public class RecipesViewModel
    {
        public List<RecipeCardViewModel> Recipes { get; set; } = new List<RecipeCardViewModel>();
        public RecipeFilterViewModel Filters { get; set; } = new RecipeFilterViewModel();
        public int TotalResults { get; set; }
        public int MatchPercent { get; set; } = 0; 
    }

    public class RecipeCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public string Summary { get; set; }
        public int ReadyInMinutes { get; set; }
        public int Servings { get; set; }
        public int Calories { get; set; }
        public int Protein { get; set; }
        public int Carbs { get; set; }
        public int Fat { get; set; }
        public List<string> DietsLabels { get; set; } = new List<string>();
        public string Difficulty { get; set; } // Easy, Medium, Hard
        public bool Vegetarian { get; set; }
        public bool Vegan { get; set; }
        public bool GlutenFree { get; set; }
        public bool DairyFree { get; set; }

        public double IngredientMatchPercentage { get; set; }
        public List<string> Ingredients { get; set; } = new List<string>();

        // New properties for smart recommendations
        public List<string> MissingIngredients { get; set; } = new List<string>();
        public int MissingIngredientsCount { get; set; }
        public string MealType { get; set; } = "";

        // Save recipe property
        public bool IsSaved { get; set; }
    }

    public class RecipeFilterViewModel
    {
        public string SearchQuery { get; set; } = "";
        public int? MinCalories { get; set; }
        public int? MaxCalories { get; set; }
        public int? MinTime { get; set; }
        public int? MaxTime { get; set; }
        public string Difficulty { get; set; } = "";
        public List<string> DietaryRestrictions { get; set; } = new List<string>();
        public List<string> IncludeIngredients { get; set; } = new List<string>();
        public List<string> ExcludeIngredients { get; set; } = new List<string>();
        public string MealType { get; set; }

        public string SortBy { get; set; } = "popularity";

        public string? Type { get; set; }
        public List<string> IngredientsAvailable { get; set; } = new();
        public List<string> Allergies { get; set; } = new();
        public List<string> Preferences { get; set; } = new();
        public bool ApplyUserPreferences { get; set; } = false;

        // New property for Spoonacular intolerances parameter (stricter than excludeIngredients)
        public List<string> Intolerances { get; set; } = new List<string>();
    }

    public class RecipeDetailViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public string Summary { get; set; }
        public int ReadyInMinutes { get; set; }
        public int Servings { get; set; }
        public int Calories { get; set; }
        public int Protein { get; set; }
        public int Carbs { get; set; }
        public int Fat { get; set; }
        public List<string> Diets { get; set; } = new List<string>();
        public List<IngredientViewModel> Ingredients { get; set; } = new List<IngredientViewModel>();
        public List<InstructionStepViewModel> Instructions { get; set; } = new List<InstructionStepViewModel>();
        public string SourceUrl { get; set; }
        public bool Vegetarian { get; set; }
        public bool Vegan { get; set; }
        public bool GlutenFree { get; set; }
        public bool DairyFree { get; set; }
    }

    public class IngredientViewModel
    {
        public string Name { get; set; }
        public string Amount { get; set; }
        public string Unit { get; set; }
        public string Image { get; set; }
    }

    public class InstructionStepViewModel
    {
        public int Number { get; set; }
        public string Step { get; set; }
    }

    // Helper classes for quantity-based ingredient matching
    public class RecipeIngredient
    {
        public string Name { get; set; } = "";
        public double Quantity { get; set; }
        public string Unit { get; set; } = "";
    }

    public class PantryIngredient
    {
        public string Name { get; set; } = "";
        public double Quantity { get; set; }
        public string Unit { get; set; } = "";
    }

    public class RecipeIngredientMatch
    {
        public string IngredientName { get; set; } = "";
        public bool IsAvailable { get; set; }
        public bool HasSufficientQuantity { get; set; }
        public string Reason { get; set; } = "";
    }
}
