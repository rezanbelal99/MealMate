using mealmate.ViewModels;

namespace mealmate.Services
{
    public class RecipeRecommendationService : IRecipeRecommendationService
    {
        private readonly IUnitConversionService _unitConversionService;

        public RecipeRecommendationService(IUnitConversionService unitConversionService)
        {
            _unitConversionService = unitConversionService;
        }

        // List of ingredients that are considered always available in every kitchen
        private static readonly HashSet<string> AlwaysAvailableIngredients = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "salt",
            "pepper",
            "black pepper",
            "sea salt",
            "kosher salt",
            "table salt",
            "water",
            "tap water"
        };

        public bool IsAlwaysAvailableIngredient(string ingredientName)
        {
            if (string.IsNullOrWhiteSpace(ingredientName))
                return false;

            var normalizedName = ingredientName.Trim().ToLower();

            // Check if the ingredient name contains any of the always-available ingredients
            return AlwaysAvailableIngredients.Any(available =>
                normalizedName.Contains(available));
        }

        public List<string> GetMissingIngredients(
            List<string> recipeIngredients,
            List<string> availableIngredients)
        {
            if (recipeIngredients == null || !recipeIngredients.Any())
                return new List<string>();

            if (availableIngredients == null)
                availableIngredients = new List<string>();

            var missingIngredients = new List<string>();

            // Normalize available ingredients for comparison
            var normalizedAvailable = availableIngredients
                .Select(i => i.Trim().ToLower())
                .ToList();

            foreach (var recipeIngredient in recipeIngredients)
            {
                // Skip if it's an always-available ingredient
                if (IsAlwaysAvailableIngredient(recipeIngredient))
                    continue;

                var normalizedRecipeIngredient = recipeIngredient.Trim().ToLower();

                // Check if user has this ingredient (using substring matching)
                // E.g., "tomato" in pantry matches "cherry tomatoes" in recipe
                bool hasIngredient = normalizedAvailable.Any(available =>
                    normalizedRecipeIngredient.Contains(available) ||
                    available.Contains(normalizedRecipeIngredient));

                if (!hasIngredient)
                {
                    missingIngredients.Add(recipeIngredient);
                }
            }

            return missingIngredients;
        }

        public List<RecipeCardViewModel> FilterByMissingIngredients(
            List<RecipeCardViewModel> recipes,
            List<string> availableIngredients,
            int maxMissingIngredients = 2)
        {
            if (recipes == null || !recipes.Any())
                return new List<RecipeCardViewModel>();

            var filteredRecipes = new List<RecipeCardViewModel>();

            foreach (var recipe in recipes)
            {
                // Get missing ingredients for this recipe
                var missingIngredients = GetMissingIngredients(
                    recipe.Ingredients,
                    availableIngredients);

                // Only include recipes missing <= maxMissingIngredients
                if (missingIngredients.Count <= maxMissingIngredients)
                {
                    recipe.MissingIngredients = missingIngredients;
                    recipe.MissingIngredientsCount = missingIngredients.Count;
                    filteredRecipes.Add(recipe);
                }
            }

            // Sort by fewest missing ingredients first (recipes with all ingredients appear first)
            return filteredRecipes
                .OrderBy(r => r.MissingIngredientsCount)
                .ThenByDescending(r => r.Calories > 0 ? r.Calories : int.MaxValue) // Secondary sort by calories
                .ToList();
        }

        // Enhanced quantity-aware matching methods
        public List<RecipeIngredientMatch> GetIngredientMatches(
            List<RecipeIngredient> recipeIngredients,
            List<PantryIngredient> pantryIngredients,
            double threshold = 0.8)
        {
            if (recipeIngredients == null || !recipeIngredients.Any())
                return new List<RecipeIngredientMatch>();

            if (pantryIngredients == null)
                pantryIngredients = new List<PantryIngredient>();

            var matches = new List<RecipeIngredientMatch>();

            foreach (var recipeIngredient in recipeIngredients)
            {
                // Skip if it's an always-available ingredient
                if (IsAlwaysAvailableIngredient(recipeIngredient.Name))
                {
                    matches.Add(new RecipeIngredientMatch
                    {
                        IngredientName = recipeIngredient.Name,
                        IsAvailable = true,
                        HasSufficientQuantity = true,
                        Reason = "Always available ingredient"
                    });
                    continue;
                }

                var normalizedRecipeName = recipeIngredient.Name.Trim().ToLower();

                // Find matching pantry item by name (using substring matching)
                var matchingPantryItem = pantryIngredients.FirstOrDefault(pantryItem =>
                {
                    var normalizedPantryName = pantryItem.Name.Trim().ToLower();
                    return normalizedRecipeName.Contains(normalizedPantryName) ||
                           normalizedPantryName.Contains(normalizedRecipeName);
                });

                if (matchingPantryItem == null)
                {
                    // No name match - ingredient is missing
                    matches.Add(new RecipeIngredientMatch
                    {
                        IngredientName = recipeIngredient.Name,
                        IsAvailable = false,
                        HasSufficientQuantity = false,
                        Reason = "Ingredient not found in pantry"
                    });
                    continue;
                }

                // Name matches - now check quantity
                bool hasSufficientQuantity = _unitConversionService.HasSufficientQuantity(
                    matchingPantryItem.Quantity,
                    matchingPantryItem.Unit,
                    recipeIngredient.Quantity,
                    recipeIngredient.Unit,
                    recipeIngredient.Name,
                    threshold);

                matches.Add(new RecipeIngredientMatch
                {
                    IngredientName = recipeIngredient.Name,
                    IsAvailable = true,
                    HasSufficientQuantity = hasSufficientQuantity,
                    Reason = hasSufficientQuantity
                        ? $"Sufficient quantity available ({matchingPantryItem.Quantity} {matchingPantryItem.Unit})"
                        : $"Insufficient quantity (have: {matchingPantryItem.Quantity} {matchingPantryItem.Unit}, need: {recipeIngredient.Quantity} {recipeIngredient.Unit})"
                });
            }

            return matches;
        }

        public List<string> GetMissingIngredientsWithQuantities(
            List<RecipeIngredient> recipeIngredients,
            List<PantryIngredient> pantryIngredients,
            double threshold = 0.8)
        {
            var matches = GetIngredientMatches(recipeIngredients, pantryIngredients, threshold);

            // Return ingredients that are either not available or don't have sufficient quantity
            return matches
                .Where(m => !m.IsAvailable || !m.HasSufficientQuantity)
                .Select(m => m.IngredientName)
                .ToList();
        }

        public List<RecipeCardViewModel> FilterByMissingIngredientsWithQuantities(
            List<RecipeCardViewModel> recipes,
            List<PantryIngredient> pantryIngredients,
            List<List<RecipeIngredient>> recipeIngredientsList,
            int maxMissingIngredients = 2,
            double threshold = 0.8)
        {
            if (recipes == null || !recipes.Any())
                return new List<RecipeCardViewModel>();

            if (recipeIngredientsList == null || recipeIngredientsList.Count != recipes.Count)
            {
                // Fallback to name-only matching if structured data not available
                var availableNames = pantryIngredients?.Select(p => p.Name).ToList() ?? new List<string>();
                return FilterByMissingIngredients(recipes, availableNames, maxMissingIngredients);
            }

            var filteredRecipes = new List<RecipeCardViewModel>();

            for (int i = 0; i < recipes.Count; i++)
            {
                var recipe = recipes[i];
                var recipeIngredients = recipeIngredientsList[i];

                // Get missing ingredients with quantity checks
                var missingIngredients = GetMissingIngredientsWithQuantities(
                    recipeIngredients,
                    pantryIngredients,
                    threshold);

                // Only include recipes missing <= maxMissingIngredients
                if (missingIngredients.Count <= maxMissingIngredients)
                {
                    recipe.MissingIngredients = missingIngredients;
                    recipe.MissingIngredientsCount = missingIngredients.Count;
                    filteredRecipes.Add(recipe);
                }
            }

            // Sort by fewest missing ingredients first
            return filteredRecipes
                .OrderBy(r => r.MissingIngredientsCount)
                .ThenByDescending(r => r.Calories > 0 ? r.Calories : int.MaxValue)
                .ToList();
        }
    }
}
