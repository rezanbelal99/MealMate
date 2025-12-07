namespace mealmate.ViewModels;

public class MyMealsViewModel
{
    public GoalsViewModel Goals { get; set; } = new GoalsViewModel();
    public CurrentIntakeViewModel Current { get; set; } = new CurrentIntakeViewModel();
    public List<StockItemViewModel> PantryItems { get; set; } = new List<StockItemViewModel>();
    public List<string> Allergies { get; set; } = new();
    public List<string> SelectedPreferences { get; set; } = new List<string>();
    public DietaryPreferencesViewModel DietaryPreferences { get; set; } = new DietaryPreferencesViewModel();
    public Dictionary<string, List<RecipeViewModel>>? MealRecommendations { get; set; }
    public DateTime CurrentDate { get; set; } = DateTime.UtcNow.Date;
}


public class MymealsCardViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Image { get; set; } = "";
    public int ReadyInMinutes { get; set; }
    public int Servings { get; set; }
    public int Calories { get; set; }
    public List<string> Ingredients { get; set; } = new List<string>(); 
    public double IngredientMatchPercentage { get; set; } 
}

    public class GoalsViewModel
    {
        public int DailyCalories { get; set; }
        public int Protein { get; set; }
        public int Carbs { get; set; }
        public int Fat { get; set; }
    }

    public class CurrentIntakeViewModel
    {
        public int Calories { get; set; }
        public int Protein { get; set; }
        public int Carbs { get; set; }
        public int Fat { get; set; }
    }

public class StockItemViewModel
{
    public string Name { get; set; }
    public double Quantity { get; set; } 
    public string Type { get; set; }
    public string Unit { get; set; }
}

    public class RecipeViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Image { get; set; } = "";
        public int ReadyInMinutes { get; set; }
        public int Servings { get; set; }
        public double Calories { get; set; }
    }
