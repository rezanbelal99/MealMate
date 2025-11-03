namespace mealmate.Models.ViewModels
{
    public class DashboardViewModel
    {
        // User Info
        public string UserFirstName { get; set; } = "User";
        public string UserInitials { get; set; } = "U";
        public string ProfilePicture { get; set; } = "avatar1";

        // Stats
        public int FridgeItemsCount { get; set; }
        public int PantryItemsCount { get; set; }
        public int SavedRecipesCount { get; set; }
        public int CookedThisWeek { get; set; }

        // Goal
        public int WeeklyGoal { get; set; } = 7;
        public int GoalPercentage => (int)((double)CookedThisWeek / WeeklyGoal * 100);

        // Collections
        public List<RecipeCardViewModel> RecommendedRecipes { get; set; } = new();
        public List<LowStockItemViewModel> LowStockItems { get; set; } = new();
        public List<TrendingRecipeViewModel> TrendingRecipes { get; set; } = new();
    }

    public class RecipeCardViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int CookTime { get; set; }
        public string Difficulty { get; set; } = string.Empty;
        public int MatchPercentage { get; set; }
        public int MissingIngredients { get; set; }
    }

    public class LowStockItemViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public int StockPercentage { get; set; }
    }

    public class TrendingRecipeViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PopularityCount { get; set; } = string.Empty;
    }
}