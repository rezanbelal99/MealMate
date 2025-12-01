using System;
using System.Collections.Generic;
using System.Linq;

namespace mealmate.Services
{
    public class UnitConversionService : IUnitConversionService
    {
        // Spoonacular unit mapping to our standardized units
        private static readonly Dictionary<string, string> SpoonacularUnitMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Volume
            { "ml", "milliliters" },
            { "l", "liters" },
            { "fl oz", "fluid ounces" },
            { "floz", "fluid ounces" },
            { "cup", "cups" },
            { "cups", "cups" },
            { "tbsp", "tablespoons" },
            { "tablespoon", "tablespoons" },
            { "tsp", "teaspoons" },
            { "teaspoon", "teaspoons" },

            // Weight
            { "g", "grams" },
            { "kg", "kilograms" },
            { "oz", "ounces" },
            { "lb", "pounds" },
            { "lbs", "pounds" },

            // Count
            { "piece", "pieces" },
            { "clove", "cloves" },
            { "serving", "servings" },
            { "can", "cans" },
            { "package", "packages" },
            { "pinches", "pinch" },
            { "dashes", "dash" },
            { "bunches", "bunch" },

            // Empty/whole
            { "", "whole" }
        };

        // Volume conversions (base unit: milliliters)
        private static readonly Dictionary<string, double> VolumeToMilliliters = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "milliliters", 1.0 },
            { "liters", 1000.0 },
            { "fluid ounces", 29.5735 },
            { "cups", 236.588 },
            { "tablespoons", 14.7868 },
            { "teaspoons", 4.92892 }
        };

        // Weight conversions (base unit: grams)
        private static readonly Dictionary<string, double> WeightToGrams = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "grams", 1.0 },
            { "kilograms", 1000.0 },
            { "ounces", 28.3495 },
            { "pounds", 453.592 }
        };

        // Approximate item conversions (count → weight in grams)
        private static readonly Dictionary<string, double> ItemApproximations = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "garlic", 5.0 },      // 1 clove garlic ≈ 5g
            { "onion", 150.0 },     // 1 whole onion ≈ 150g
            { "egg", 50.0 },        // 1 whole egg ≈ 50g
            { "tomato", 120.0 },    // 1 whole tomato ≈ 120g
            { "potato", 180.0 },    // 1 whole potato ≈ 180g
            { "carrot", 60.0 },     // 1 whole carrot ≈ 60g
            { "lemon", 80.0 },      // 1 whole lemon ≈ 80g
            { "lime", 50.0 },       // 1 whole lime ≈ 50g
            { "banana", 120.0 },    // 1 whole banana ≈ 120g
            { "apple", 180.0 }      // 1 whole apple ≈ 180g
        };

        public string NormalizeSpoonacularUnit(string spoonacularUnit)
        {
            if (string.IsNullOrWhiteSpace(spoonacularUnit))
                return "whole";

            var normalized = spoonacularUnit.Trim();

            // Try direct mapping first
            if (SpoonacularUnitMap.TryGetValue(normalized, out var mappedUnit))
                return mappedUnit;

            // If already in our standard format, return as-is
            if (VolumeToMilliliters.ContainsKey(normalized) ||
                WeightToGrams.ContainsKey(normalized) ||
                IsCountUnit(normalized))
                return normalized.ToLower();

            // Unknown unit - return as-is lowercase
            return normalized.ToLower();
        }

        public bool AreUnitsConvertible(string fromUnit, string toUnit)
        {
            if (string.IsNullOrWhiteSpace(fromUnit) || string.IsNullOrWhiteSpace(toUnit))
                return false;

            var from = fromUnit.ToLower();
            var to = toUnit.ToLower();

            // Same unit is always convertible
            if (from == to)
                return true;

            // Check if both are volume units
            if (VolumeToMilliliters.ContainsKey(from) && VolumeToMilliliters.ContainsKey(to))
                return true;

            // Check if both are weight units
            if (WeightToGrams.ContainsKey(from) && WeightToGrams.ContainsKey(to))
                return true;

            // Count units can sometimes be converted with approximations
            // but not directly convertible
            return false;
        }

        public double? ConvertQuantity(double quantity, string fromUnit, string toUnit)
        {
            if (quantity <= 0)
                return null;

            var from = fromUnit?.ToLower() ?? "";
            var to = toUnit?.ToLower() ?? "";

            // Same unit - no conversion needed
            if (from == to)
                return quantity;

            // Volume conversions
            if (VolumeToMilliliters.ContainsKey(from) && VolumeToMilliliters.ContainsKey(to))
            {
                var milliliters = quantity * VolumeToMilliliters[from];
                return milliliters / VolumeToMilliliters[to];
            }

            // Weight conversions
            if (WeightToGrams.ContainsKey(from) && WeightToGrams.ContainsKey(to))
            {
                var grams = quantity * WeightToGrams[from];
                return grams / WeightToGrams[to];
            }

            // Cannot convert between different categories
            return null;
        }

        public double? ConvertWithApproximation(double quantity, string fromUnit, string toUnit, string ingredientName)
        {
            if (quantity <= 0 || string.IsNullOrWhiteSpace(ingredientName))
                return null;

            // Try direct conversion first
            var directConversion = ConvertQuantity(quantity, fromUnit, toUnit);
            if (directConversion.HasValue)
                return directConversion;

            var from = fromUnit?.ToLower() ?? "";
            var to = toUnit?.ToLower() ?? "";
            var ingredient = ingredientName.ToLower();

            // Count to weight approximation
            if (IsCountUnit(from) && WeightToGrams.ContainsKey(to))
            {
                // Find matching ingredient approximation
                var matchedKey = ItemApproximations.Keys
                    .FirstOrDefault(key => ingredient.Contains(key));

                if (matchedKey != null)
                {
                    var gramsPerItem = ItemApproximations[matchedKey];
                    var totalGrams = quantity * gramsPerItem;
                    return totalGrams / WeightToGrams[to];
                }
            }

            // Weight to count approximation (reverse)
            if (WeightToGrams.ContainsKey(from) && IsCountUnit(to))
            {
                var matchedKey = ItemApproximations.Keys
                    .FirstOrDefault(key => ingredient.Contains(key));

                if (matchedKey != null)
                {
                    var gramsPerItem = ItemApproximations[matchedKey];
                    var totalGrams = quantity * WeightToGrams[from];
                    return totalGrams / gramsPerItem;
                }
            }

            // No approximation available
            return null;
        }

        public bool HasSufficientQuantity(
            double userQuantity,
            string userUnit,
            double requiredQuantity,
            string requiredUnit,
            string ingredientName,
            double threshold = 0.8)
        {
            if (userQuantity <= 0 || requiredQuantity <= 0)
                return false;

            if (threshold < 0 || threshold > 1)
                threshold = 0.8; // Default to 80%

            var normalizedUserUnit = NormalizeSpoonacularUnit(userUnit ?? "");
            var normalizedRequiredUnit = NormalizeSpoonacularUnit(requiredUnit ?? "");

            // Try direct conversion
            var convertedQuantity = ConvertQuantity(userQuantity, normalizedUserUnit, normalizedRequiredUnit);

            if (!convertedQuantity.HasValue)
            {
                // Try approximate conversion
                convertedQuantity = ConvertWithApproximation(
                    userQuantity,
                    normalizedUserUnit,
                    normalizedRequiredUnit,
                    ingredientName ?? "");
            }

            if (!convertedQuantity.HasValue)
            {
                // Cannot convert - assume user has enough (graceful degradation)
                return true;
            }

            // Check if user has at least threshold% of required quantity
            var requiredThreshold = requiredQuantity * threshold;
            return convertedQuantity.Value >= requiredThreshold;
        }

        private bool IsCountUnit(string unit)
        {
            if (string.IsNullOrWhiteSpace(unit))
                return false;

            var countUnits = new[] { "pieces", "cloves", "whole", "servings", "cans", "packages", "pinch", "dash", "bunch" };
            return countUnits.Contains(unit.ToLower());
        }
    }
}
