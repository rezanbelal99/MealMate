using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mealmate.Migrations
{
    /// <inheritdoc />
    public partial class StandardizeUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Standardize existing PantryItem units
            migrationBuilder.Sql(@"
                -- Fix the typo: deciliter → deciliters
                UPDATE PantryItems SET Unit = 'deciliters' WHERE Unit = 'deciliter';

                -- Normalize abbreviations to full names
                UPDATE PantryItems SET Unit = 'milliliters' WHERE Unit IN ('ml', 'mL', 'ML');
                UPDATE PantryItems SET Unit = 'liters' WHERE Unit IN ('l', 'L');
                UPDATE PantryItems SET Unit = 'grams' WHERE Unit IN ('g', 'G');
                UPDATE PantryItems SET Unit = 'kilograms' WHERE Unit IN ('kg', 'Kg', 'KG');
                UPDATE PantryItems SET Unit = 'tablespoons' WHERE Unit IN ('Tbsp', 'tbsp', 'tablespoon');
                UPDATE PantryItems SET Unit = 'teaspoons' WHERE Unit IN ('tsp', 'teaspoon');
                UPDATE PantryItems SET Unit = 'ounces' WHERE Unit IN ('oz', 'Oz');
                UPDATE PantryItems SET Unit = 'pounds' WHERE Unit IN ('lb', 'lbs', 'Lb');
                UPDATE PantryItems SET Unit = 'fluid ounces' WHERE Unit IN ('fl oz', 'floz');
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Note: This migration standardizes unit data but doesn't provide a rollback
            // as the original inconsistent values cannot be reliably restored
        }
    }
}
