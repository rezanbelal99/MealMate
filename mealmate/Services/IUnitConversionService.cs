namespace mealmate.Services
{
    public interface IUnitConversionService
    {
        /// <summary>
        /// Normalizes Spoonacular unit formats to our standardized unit names.
        /// E.g., "ml" → "milliliters", "Tbsp" → "tablespoons"
        /// </summary>
        string NormalizeSpoonacularUnit(string spoonacularUnit);

        /// <summary>
        /// Determines if two units can be converted (same category: volume or weight).
        /// Returns false for incompatible conversions like cups → grams.
        /// </summary>
        bool AreUnitsConvertible(string fromUnit, string toUnit);

        /// <summary>
        /// Converts a quantity from one unit to another within the same category.
        /// Returns null if conversion is not possible.
        /// </summary>
        /// <param name="quantity">The amount to convert</param>
        /// <param name="fromUnit">Source unit (normalized)</param>
        /// <param name="toUnit">Target unit (normalized)</param>
        /// <returns>Converted quantity or null if conversion impossible</returns>
        double? ConvertQuantity(double quantity, string fromUnit, string toUnit);

        /// <summary>
        /// Attempts conversion using item-specific approximations for cross-category conversions.
        /// E.g., "3 cloves garlic" to grams using the approximation that 1 clove ≈ 5g.
        /// </summary>
        /// <param name="quantity">The amount to convert</param>
        /// <param name="fromUnit">Source unit (normalized)</param>
        /// <param name="toUnit">Target unit (normalized)</param>
        /// <param name="ingredientName">Ingredient name for context-specific conversions</param>
        /// <returns>Approximate converted quantity or null if not possible</returns>
        double? ConvertWithApproximation(double quantity, string fromUnit, string toUnit, string ingredientName);

        /// <summary>
        /// Checks if the user has sufficient quantity of an ingredient.
        /// Uses 80% threshold by default - user needs at least 80% of the required amount.
        /// Attempts unit conversion if units differ.
        /// </summary>
        /// <param name="userQuantity">Amount user has</param>
        /// <param name="userUnit">Unit of user's quantity (normalized)</param>
        /// <param name="requiredQuantity">Amount recipe requires</param>
        /// <param name="requiredUnit">Unit of required quantity (normalized)</param>
        /// <param name="ingredientName">Ingredient name for approximate conversions</param>
        /// <param name="threshold">Minimum percentage required (0.0-1.0), default 0.8</param>
        /// <returns>True if user has at least threshold% of required quantity</returns>
        bool HasSufficientQuantity(
            double userQuantity,
            string userUnit,
            double requiredQuantity,
            string requiredUnit,
            string ingredientName,
            double threshold = 0.8);
    }
}
