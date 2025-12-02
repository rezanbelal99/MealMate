using mealmate.ViewModels;

namespace mealmate.Services
{
    public interface IRecipeRecommendationService
    {
        /// <summary>
        /// Returns true if the ingredient is always available in every kitchen (salt, pepper, water)
        /// These ingredients are excluded from missing ingredient counts
        /// </summary>
        bool IsAlwaysAvailableIngredient(string ingredientName);

        /// <summary>
        /// Calculates which ingredients from a recipe are missing from the user's pantry
        /// Always-available ingredients (salt, pepper, water) are excluded from the result
        /// </summary>
        /// <param name="recipeIngredients">List of ingredients required by the recipe</param>
        /// <param name="availableIngredients">List of ingredients the user has in their pantry/fridge</param>
        /// <returns>List of ingredient names that the user doesn't have</returns>
        List<string> GetMissingIngredients(
            List<string> recipeIngredients,
            List<string> availableIngredients);

        /// <summary>
        /// Filters recipes to only include those where the user is missing at most maxMissingIngredients
        /// Populates MissingIngredients and MissingIngredientsCount properties on each recipe
        /// Returns recipes sorted by fewest missing ingredients first
        /// </summary>
        /// <param name="recipes">List of recipe cards to filter</param>
        /// <param name="availableIngredients">List of ingredients the user has</param>
        /// <param name="maxMissingIngredients">Maximum number of missing ingredients allowed (default: 2)</param>
        /// <returns>Filtered and sorted list of recipes</returns>
        List<RecipeCardViewModel> FilterByMissingIngredients(
            List<RecipeCardViewModel> recipes,
            List<string> availableIngredients,
            int maxMissingIngredients = 2);

        /// <summary>
        /// Enhanced method that matches recipe ingredients with pantry ingredients,
        /// checking both name matching and quantity sufficiency using unit conversions
        /// </summary>
        /// <param name="recipeIngredients">List of recipe ingredients with quantities and units</param>
        /// <param name="pantryIngredients">List of user's pantry ingredients with quantities and units</param>
        /// <param name="threshold">Minimum percentage required (0.0-1.0), default 0.8 (80%)</param>
        /// <returns>List of ingredient match results with availability and quantity status</returns>
        List<RecipeIngredientMatch> GetIngredientMatches(
            List<RecipeIngredient> recipeIngredients,
            List<PantryIngredient> pantryIngredients,
            double threshold = 0.8);

        /// <summary>
        /// Quantity-aware version of GetMissingIngredients that checks both name and quantity
        /// Uses unit conversions and 80% threshold by default
        /// </summary>
        /// <param name="recipeIngredients">List of recipe ingredients with quantities and units</param>
        /// <param name="pantryIngredients">List of user's pantry ingredients with quantities and units</param>
        /// <param name="threshold">Minimum percentage required (0.0-1.0), default 0.8 (80%)</param>
        /// <returns>List of ingredient names that are missing or insufficient</returns>
        List<string> GetMissingIngredientsWithQuantities(
            List<RecipeIngredient> recipeIngredients,
            List<PantryIngredient> pantryIngredients,
            double threshold = 0.8);

        /// <summary>
        /// Quantity-aware version of FilterByMissingIngredients that checks quantities with unit conversions
        /// Falls back to name-only matching if structured ingredient data is unavailable
        /// </summary>
        /// <param name="recipes">List of recipe cards to filter</param>
        /// <param name="pantryIngredients">List of user's pantry ingredients with quantities and units</param>
        /// <param name="recipeIngredientsList">List of ingredient lists for each recipe (must match recipes count)</param>
        /// <param name="maxMissingIngredients">Maximum number of missing ingredients allowed (default: 2)</param>
        /// <param name="threshold">Minimum percentage required (0.0-1.0), default 0.8 (80%)</param>
        /// <returns>Filtered and sorted list of recipes</returns>
        List<RecipeCardViewModel> FilterByMissingIngredientsWithQuantities(
            List<RecipeCardViewModel> recipes,
            List<PantryIngredient> pantryIngredients,
            List<List<RecipeIngredient>> recipeIngredientsList,
            int maxMissingIngredients = 2,
            double threshold = 0.8);
    }
}
