# MealMate API Sequence Diagrams

## Overview

This directory contains PlantUML sequence diagrams documenting the API usage and data flow for the **Find Recipes** and **My Meals** features in the MealMate application.

These diagrams provide detailed documentation of:
- HTTP request/response flows
- Authentication and authorization
- Database queries with eager loading
- External API integration (Spoonacular)
- Service layer interactions
- Frontend-backend communication

## Purpose

- **Onboarding:** Help new developers understand the application architecture
- **Documentation:** Serve as living documentation of API endpoints and flows
- **Debugging:** Visualize the complete request-response cycle for troubleshooting
- **Design Review:** Enable architectural discussions and design decisions

---

## Files

### 1. FIND_RECIPES_SEQUENCES.puml

Contains **4 sequence diagrams** for the Find Recipes feature:

| Diagram | Description | Endpoint |
|---------|-------------|----------|
| **1. Initial Page Load** | User navigates to Recipes page, loads user preferences, fetches initial recipes | `GET /Recipes/Index` |
| **2. Search/Filter Recipes** | User applies filters, AJAX request to search recipes with criteria | `POST /Recipes/Search` |
| **3. View Recipe Details** | User clicks "View Recipe", fetches full recipe details from Spoonacular | `GET /Recipes/GetRecipeDetails?id={id}` |
| **4. Add Recipe to Meal** | User adds recipe to meal plan (currently placeholder implementation) | `POST /Recipes/AddToMeal` |

**Key Features:**
- User preference loading (nutrition goals, dietary restrictions, allergies)
- Spoonacular API integration with detailed query parameters
- Recipe filtering and search
- Detailed recipe information with ingredients and instructions

### 2. MY_MEALS_SEQUENCES.puml

Contains **2 sequence diagrams** for the My Meals feature (+ 1 reference diagram):

| Diagram | Description | Endpoint |
|---------|-------------|----------|
| **1. Initial Page Load** | User navigates to My Meals page, loads nutrition goals, pantry items, dietary preferences | `GET /MyMeals/Index` |
| **2. Search Recipes by Meal Type** | User selects meal type tab, fetches recipes for breakfast/lunch/dinner/snack | `POST /MyMeals/Search` |
| **3. Cross-Feature References** | Reference diagram showing how My Meals uses Find Recipes endpoints | (Reference only) |

**Key Features:**
- Parallel database queries (nutrition goals, pantry items, dietary preferences)
- Meal type filtering
- Cross-feature integration with Find Recipes endpoints

**Note:** My Meals reuses the following Find Recipes flows:
- **View Recipe Details** → Find Recipes Diagram 3
- **Add Recipe to Meal** → Find Recipes Diagram 4

---

## How to View/Render the Diagrams

### Option 1: Visual Studio Code (Recommended)

1. **Install PlantUML Extension:**
   - Open VS Code
   - Go to Extensions (`Cmd+Shift+X` on Mac, `Ctrl+Shift+X` on Windows)
   - Search for "PlantUML" by jebbs
   - Install the extension

2. **Install Prerequisites:**
   - **Java:** PlantUML requires Java Runtime Environment (JRE)
     ```bash
     brew install openjdk  # macOS
     sudo apt install default-jre  # Ubuntu/Debian
     ```
   - **Graphviz (Optional but recommended):**
     ```bash
     brew install graphviz  # macOS
     sudo apt install graphviz  # Ubuntu/Debian
     ```

3. **View Diagrams:**
   - Open any `.puml` file in VS Code
   - Press `Alt+D` (or `Option+D` on Mac) to preview the diagram
   - Use `Cmd+Shift+P` → "PlantUML: Preview Current Diagram" for full preview

4. **Export Diagrams:**
   - `Cmd+Shift+P` → "PlantUML: Export Current Diagram"
   - Choose format: PNG, SVG, PDF, etc.

### Option 2: JetBrains IDEs (IntelliJ, Rider, WebStorm)

1. **Built-in Support:**
   - JetBrains IDEs have built-in PlantUML support
   - Simply open a `.puml` file
   - Diagram preview appears in the right panel

2. **Export:**
   - Right-click on diagram preview
   - Select "Export to File"
   - Choose format (PNG, SVG, etc.)

### Option 3: Online PlantUML Server

1. **PlantUML Web Server:**
   - Go to: [http://www.plantuml.com/plantuml/uml/](http://www.plantuml.com/plantuml/uml/)
   - Copy and paste the PlantUML code from any diagram
   - View the rendered diagram instantly
   - Download as PNG/SVG

2. **PlantUML Editor (with live preview):**
   - Go to: [https://www.planttext.com/](https://www.planttext.com/)
   - Paste PlantUML code
   - Edit and see live updates

### Option 4: Command Line (plantuml.jar)

1. **Install PlantUML:**
   ```bash
   # macOS (via Homebrew)
   brew install plantuml

   # Ubuntu/Debian
   sudo apt install plantuml

   # Or download JAR directly
   wget https://sourceforge.net/projects/plantuml/files/plantuml.jar/download -O plantuml.jar
   ```

2. **Render Single Diagram:**
   ```bash
   plantuml FIND_RECIPES_SEQUENCES.puml
   # Generates PNG files for each diagram
   ```

3. **Render All Diagrams:**
   ```bash
   plantuml *.puml
   ```

4. **Export as SVG:**
   ```bash
   plantuml -tsvg FIND_RECIPES_SEQUENCES.puml
   ```

---

## Diagram Index

### Find Recipes Feature (4 diagrams)

1. **FindRecipes_InitialPageLoad**
   - **Flow:** Browser → RecipesController → UserManager → Database → SpoonacularService → Spoonacular API
   - **Key Participants:** 8 (Browser, JS, Controller, UserManager, DbContext, Database, SpoonacularService, Spoonacular API)
   - **Highlights:**
     - [Authorize] authentication
     - Eager loading with Include() and ThenInclude()
     - User preference extraction
     - Default filter construction
     - Initial recipe search (12 results)

2. **FindRecipes_SearchFilterRecipes**
   - **Flow:** User → recipes.js → RecipesController → SpoonacularService → Spoonacular API
   - **Key Participants:** 5 (User, JS, Controller, SpoonacularService, Spoonacular API)
   - **Highlights:**
     - AJAX POST with RecipeFilterViewModel
     - Complex query string construction with URL encoding
     - Multiple filter types (calories, time, diet, ingredients, sort)
     - Error handling with try-catch
     - JSON response structure

3. **FindRecipes_ViewRecipeDetails**
   - **Flow:** User → recipes.js → RecipesController → SpoonacularService → Spoonacular API
   - **Key Participants:** 5 (User, JS, Controller, SpoonacularService, Spoonacular API)
   - **Highlights:**
     - Recipe ID parameter
     - Spoonacular API detailed information endpoint
     - Nutrition extraction (Calories, Protein, Carbs, Fat)
     - Ingredient mapping with images
     - Instruction step mapping
     - Modal display

4. **FindRecipes_AddRecipeToMeal**
   - **Flow:** User → recipes.js → RecipesController → ILogger
   - **Key Participants:** 4 (User, JS, Controller, Logger)
   - **Highlights:**
     - Meal type selection (breakfast, lunch, dinner, snack)
     - Placeholder implementation (logs only)
     - Future database schema notes
     - Success/error response handling

### My Meals Feature (2 diagrams + 1 reference)

5. **MyMeals_InitialPageLoad**
   - **Flow:** Browser → MyMealsController → UserManager → Database (parallel queries) → PantryService
   - **Key Participants:** 6 (Browser, Controller, UserManager, DbContext, Database, PantryService)
   - **Highlights:**
     - Parallel database queries (nutrition goals, pantry items, fridge items, dietary preferences)
     - Default nutrition goals if not set
     - Stock item mapping (pantry + fridge)
     - Allergy and preference extraction
     - Hardcoded current intake values
     - MyMealsViewModel construction

6. **MyMeals_SearchRecipesByMealType**
   - **Flow:** User → Frontend JS → MyMealsController → SpoonacularService → Spoonacular API
   - **Key Participants:** 5 (User, JS, Controller, SpoonacularService, Spoonacular API)
   - **Highlights:**
     - Meal type tab selection
     - Type parameter mapping (breakfast, lunch, dinner, snack)
     - [AllowAnonymous] within [Authorize] class
     - 9 recipe results for meal type
     - Recipe carousel display
     - Cross-feature integration notes

7. **MyMeals_CrossFeatureReferences** (Reference diagram)
   - **Flow:** My Meals → Find Recipes Diagram 3 & 4
   - **Purpose:** Shows how My Meals reuses Find Recipes endpoints
   - **Highlights:**
     - Shared RecipesController endpoints
     - Shared SpoonacularService
     - Shared ViewModels
     - Component reuse pattern

---

## Architecture Highlights

### Participants

All diagrams follow a consistent participant ordering (left to right):

1. **Browser/User** - Client/Actor
2. **Frontend JavaScript** - Client-side logic (recipes.js, mymeals.js)
3. **Controller** - ASP.NET Core MVC Controllers (RecipesController, MyMealsController)
4. **UserManager** - ASP.NET Core Identity for authentication
5. **Service** - Business logic layer (SpoonacularService, PantryService)
6. **ApplicationDbContext** - Entity Framework Core ORM
7. **Database** - SQLite database
8. **External API** - Spoonacular API

### Common Elements

#### Authentication
- `[Authorize]` attribute on controllers
- `UserManager.GetUserId(User)` for user identification
- Authorization header in AJAX requests

#### Database Queries
- Eager loading with `Include()` and `ThenInclude()`
- `WHERE` clauses for user-specific data
- `FirstOrDefaultAsync()` for single results
- Async/await patterns throughout

#### HTTP Communication
- Full query strings shown for GET requests
- JSON body structure for POST requests
- Content-Type and Authorization headers
- Response status codes and JSON structure

#### Error Handling
- Try-catch blocks in all API methods
- ILogger for error logging
- Consistent error response format: `{ success: false, message: "..." }`

#### External API Integration
- API key from configuration (appsettings.json)
- Query parameter construction with `Uri.EscapeDataString()`
- JSON deserialization with `PropertyNameCaseInsensitive`
- Response mapping to ViewModels

### Color Coding

Diagrams use color-coded messages for clarity:

- **#LightBlue** - HTTP/API calls
- **#LightGreen** - Database operations
- **#LightCoral** - Error handling
- **#LightYellow** - Async operations

---

## API Endpoints Summary

### Find Recipes

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/Recipes` | Initial page load with user preferences | Required |
| POST | `/Recipes/Search` | Search recipes with filters | Required |
| GET | `/Recipes/GetRecipeDetails?id={id}` | Get detailed recipe information | Required |
| POST | `/Recipes/AddToMeal` | Add recipe to meal plan (placeholder) | Required |
| GET | `/Recipes/GetPantryItems` | Fetch user's pantry items | Required |

### My Meals

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/MyMeals` | Initial page load with goals, pantry, preferences | Required |
| POST | `/MyMeals/Search` | Search recipes by meal type | [AllowAnonymous]* |
| GET | `/MyMeals/TestMealRecipes?mealType={type}` | Test endpoint for meal recipes | [AllowAnonymous] |

*Note: [AllowAnonymous] within [Authorize] class - may not work without authentication

### External (Spoonacular API)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/recipes/complexSearch` | Search recipes with complex filters |
| GET | `/recipes/{id}/information` | Get detailed recipe information with nutrition |

---

## Technology Stack

- **Backend:** ASP.NET Core 8.0 MVC
- **Database:** SQLite with Entity Framework Core
- **Authentication:** ASP.NET Core Identity
- **External API:** Spoonacular API (recipe data)
- **Frontend:** JavaScript (AJAX), HTML, CSS
- **ORM:** Entity Framework Core with eager loading

---

## File Structure

```
/mealmate/
├── FIND_RECIPES_SEQUENCES.puml      # Find Recipes feature (4 diagrams)
├── MY_MEALS_SEQUENCES.puml          # My Meals feature (2 diagrams + reference)
├── SEQUENCE_DIAGRAMS_README.md      # This file
├── Controllers/
│   ├── RecipesController.cs         # /Recipes/Index, /Recipes/Search, etc.
│   └── MyMealsController.cs         # /MyMeals/Index, /MyMeals/Search
├── Services/
│   ├── SpoonacularService.cs        # External API integration
│   └── PantryService.cs             # Database operations for pantry
├── ViewModels/
│   ├── RecipesViewModel.cs          # Recipe-related view models
│   └── MyMealsViewModel.cs          # My Meals view models
├── Data/
│   ├── ApplicationDbContext.cs      # EF Core database context
│   └── ApplicationUser.cs           # User entity with navigation properties
└── wwwroot/js/
    └── recipes.js                    # Frontend JavaScript for recipes
```

---

## Contributing

When updating the API or adding new features:

1. Update the corresponding sequence diagram
2. Ensure all parameters and response structures are accurate
3. Add notes for placeholder implementations
4. Update this README if new endpoints are added
5. Verify diagrams render correctly in PlantUML viewer

---

## Related Documentation

- **ASP.NET Core Docs:** [https://docs.microsoft.com/aspnet/core/](https://docs.microsoft.com/aspnet/core/)
- **PlantUML Language Reference:** [https://plantuml.com/sequence-diagram](https://plantuml.com/sequence-diagram)
- **Spoonacular API Docs:** [https://spoonacular.com/food-api/docs](https://spoonacular.com/food-api/docs)
- **Entity Framework Core:** [https://docs.microsoft.com/ef/core/](https://docs.microsoft.com/ef/core/)

---

## Troubleshooting

### Diagrams Not Rendering

**Problem:** PlantUML diagrams show syntax errors or don't render

**Solutions:**
1. Verify Java is installed: `java -version`
2. Install Graphviz: `brew install graphviz` (macOS) or `sudo apt install graphviz` (Linux)
3. Check PlantUML extension is installed in VS Code
4. Try rendering online: [http://www.plantuml.com/plantuml/uml/](http://www.plantuml.com/plantuml/uml/)

### Syntax Errors

**Problem:** PlantUML shows "Syntax Error" in diagram

**Solutions:**
1. Ensure all `@startuml` have matching `@enduml`
2. Check for unbalanced `activate`/`deactivate`
3. Verify all `alt`/`par` have matching `end`
4. Validate participant names don't have special characters (use quotes if needed)

### Large File Size

**Problem:** Diagrams take long to render or crash editor

**Solutions:**
1. Render individual diagrams instead of entire file
2. Export as SVG instead of PNG for smaller file size
3. Use online renderer for one-time viewing
4. Split into smaller files if needed

---

## Version History

- **v1.0** - Initial creation with 6 diagrams (4 Find Recipes + 2 My Meals + 1 reference)
- Created: November 29, 2025
- Last Updated: November 29, 2025

---

## License

Part of the MealMate project. Internal documentation for development team.