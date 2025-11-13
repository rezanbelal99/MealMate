namespace mealmate.ViewModels
{
    public class MyMealsViewModel
    {
        // Mål for brukeren
        public GoalsViewModel Goals { get; set; } = new GoalsViewModel();

        // Dagens inntak
        public CurrentIntakeViewModel Current { get; set; } = new CurrentIntakeViewModel();

        // Oppskrifter for hvert måltidstype
        public Dictionary<string, List<RecipeViewModel>>? MealRecommendations { get; set; }
        // Nøkkel: "Breakfast", "Lunch", "Dinner", "Snacks"
        // Verdi: liste av oppskrifter for den typen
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

    // Enkel oppskriftsmodell
    public class RecipeViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Image { get; set; } = "";
        public int ReadyInMinutes { get; set; }
        public int Servings { get; set; }
        public double Calories { get; set; }
    }
}