using System.Text.Json;
using System.Text.Json.Serialization;
using mealmate.ViewModels;

namespace mealmate.Services
{
    public class SpoonacularService : ISpoonacularService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<SpoonacularService> _logger;

        public SpoonacularService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<SpoonacularService> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://api.spoonacular.com/");
            _apiKey = configuration["Spoonacular:ApiKey"] ?? "";
            _logger = logger;
            _logger.LogInformation($"Spoonacular API key loaded: {_apiKey.Substring(0, 5)}...");

        }

        public async Task<RecipesViewModel> SearchRecipesAsync(RecipeFilterViewModel filters, int offset = 0, int number = 12)
        {
            try
            {
                var queryParams = new List<string>
                {
                    $"apiKey={_apiKey}",
                    $"number={number}",
                    $"offset={offset}",
                    "addRecipeNutrition=true",
                    "fillIngredients=true"
                };

                if (!string.IsNullOrWhiteSpace(filters.SearchQuery))
                {
                    queryParams.Add($"query={Uri.EscapeDataString(filters.SearchQuery)}");
                }
                
                if (!string.IsNullOrWhiteSpace(filters.Type))
                {
                    queryParams.Add($"type={Uri.EscapeDataString(filters.Type)}");
                }

                if (filters.MaxCalories.HasValue)
                    queryParams.Add($"maxCalories={filters.MaxCalories.Value}");

                if (filters.MinCalories.HasValue)
                    queryParams.Add($"minCalories={filters.MinCalories.Value}");

                if (filters.MaxTime.HasValue)
                    queryParams.Add($"maxReadyTime={filters.MaxTime.Value}");

                if (filters.DietaryRestrictions != null && filters.DietaryRestrictions.Any())
                {
                    var diet = string.Join(",", filters.DietaryRestrictions.Select(d => d.ToLower()));
                    queryParams.Add($"diet={Uri.EscapeDataString(diet)}");
                }

                if (filters.IncludeIngredients != null && filters.IncludeIngredients.Any())
                {
                    var ingredients = string.Join(",", filters.IncludeIngredients);
                    queryParams.Add($"includeIngredients={Uri.EscapeDataString(ingredients)}");
                }

                if (filters.ExcludeIngredients != null && filters.ExcludeIngredients.Any())
                {
                    var ingredients = string.Join(",", filters.ExcludeIngredients);
                    queryParams.Add($"excludeIngredients={Uri.EscapeDataString(ingredients)}");
                }

                if (!string.IsNullOrWhiteSpace(filters.SortBy))
                    queryParams.Add($"sort={filters.SortBy}");

                var query = string.Join("&", queryParams);
                var response = await _httpClient.GetAsync($"recipes/complexSearch?{query}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Spoonacular API error: {response.StatusCode}");
                    return new RecipesViewModel();
                }

                var content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                var apiResponse = JsonSerializer.Deserialize<SpoonacularSearchResponse>(content, options);

                if (apiResponse == null || apiResponse.Results == null)
                    return new RecipesViewModel();

                var recipes = apiResponse.Results.Select(r => new RecipeCardViewModel
                {
                    Id = r.Id,
                    Title = r.Title,
                    Image = r.Image,
                    Summary = CleanHtmlTags(r.Summary ?? ""),
                    ReadyInMinutes = r.ReadyInMinutes,
                    Servings = r.Servings,
                    Calories = GetCaloriesFromNutrition(r.Nutrition),
                    DietsLabels = r.Diets ?? new List<string>(),
                    Difficulty = CalculateDifficulty(r.ReadyInMinutes),
                    Vegetarian = r.Vegetarian,
                    Vegan = r.Vegan,
                    GlutenFree = r.GlutenFree,
                    DairyFree = r.DairyFree
                }).ToList();

                return new RecipesViewModel
                {
                    Recipes = recipes,
                    Filters = filters,
                    TotalResults = apiResponse.TotalResults
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching recipes");
                return new RecipesViewModel();
            }
        }

        public async Task<RecipeDetailViewModel> GetRecipeDetailsAsync(int recipeId)
        {
            try
            {
                var query = $"apiKey={_apiKey}&includeNutrition=true";
                var response = await _httpClient.GetAsync($"recipes/{recipeId}/information?{query}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Spoonacular API error: {response.StatusCode}");
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                var recipe = JsonSerializer.Deserialize<SpoonacularRecipeDetail>(content, options);
                if (recipe == null) return null;

                var detail = new RecipeDetailViewModel
                {
                    Id = recipe.Id,
                    Title = recipe.Title,
                    Image = recipe.Image,
                    Summary = CleanHtmlTags(recipe.Summary ?? ""),
                    ReadyInMinutes = recipe.ReadyInMinutes,
                    Servings = recipe.Servings,
                    Calories = GetCaloriesFromNutritionDetail(recipe.Nutrition),
                    Protein = GetNutrientValue(recipe.Nutrition, "Protein"),
                    Carbs = GetNutrientValue(recipe.Nutrition, "Carbohydrates"),
                    Fat = GetNutrientValue(recipe.Nutrition, "Fat"),
                    Diets = recipe.Diets ?? new List<string>(),
                    SourceUrl = recipe.SourceUrl,
                    Vegetarian = recipe.Vegetarian,
                    Vegan = recipe.Vegan,
                    GlutenFree = recipe.GlutenFree,
                    DairyFree = recipe.DairyFree
                };

                // Map ingredients
                if (recipe.ExtendedIngredients != null)
                {
                    detail.Ingredients = recipe.ExtendedIngredients.Select(i => new IngredientViewModel
                    {
                        Name = i.Name,
                        Amount = i.Amount.ToString("0.##"),
                        Unit = i.Unit,
                        Image = $"https://spoonacular.com/cdn/ingredients_100x100/{i.Image}"
                    }).ToList();
                }

                // Map instructions
                if (recipe.AnalyzedInstructions != null && recipe.AnalyzedInstructions.Any())
                {
                    var steps = recipe.AnalyzedInstructions.FirstOrDefault()?.Steps;
                    if (steps != null)
                    {
                        detail.Instructions = steps.Select(s => new InstructionStepViewModel
                        {
                            Number = s.Number,
                            Step = s.Step
                        }).ToList();
                    }
                }

                return detail;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recipe details");
                return null;
            }
        }

        public async Task<List<RecipeViewModel>> GetTrendingRecipesAsync(int number = 6)
        {
            try
            {
                var queryParams = new List<string>
                {
                    $"apiKey={_apiKey}",
                    $"number={number}",
                    "sort=popularity",
                    "sortDirection=desc",
                    "addRecipeNutrition=true"
                };

                var query = string.Join("&", queryParams);
                var response = await _httpClient.GetAsync($"recipes/complexSearch?{query}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Spoonacular API error: {response.StatusCode}");
                    return new List<RecipeViewModel>();
                }

                var content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                var apiResponse = JsonSerializer.Deserialize<SpoonacularSearchResponse>(content, options);

                if (apiResponse == null || apiResponse.Results == null)
                    return new List<RecipeViewModel>();

                var recipes = apiResponse.Results.Select(r => new RecipeViewModel
                {
                    Id = r.Id,
                    Title = r.Title,
                    Image = r.Image,
                    ReadyInMinutes = r.ReadyInMinutes,
                    Servings = r.Servings,
                    Calories = GetCaloriesFromNutrition(r.Nutrition)
                }).ToList();

                return recipes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting trending recipes");
                return new List<RecipeViewModel>();
            }
        }

        private int GetCaloriesFromNutrition(SpoonacularNutrition nutrition)
        {
            if (nutrition?.Nutrients == null) return 0;
            var calories = nutrition.Nutrients.FirstOrDefault(n => n.Name == "Calories");
            return calories != null ? (int)calories.Amount : 0;
        }

        private int GetCaloriesFromNutritionDetail(SpoonacularNutritionDetail nutrition)
        {
            if (nutrition?.Nutrients == null) return 0;
            var calories = nutrition.Nutrients.FirstOrDefault(n => n.Name == "Calories");
            return calories != null ? (int)calories.Amount : 0;
        }

        private int GetNutrientValue(SpoonacularNutritionDetail nutrition, string nutrientName)
        {
            if (nutrition?.Nutrients == null) return 0;
            var nutrient = nutrition.Nutrients.FirstOrDefault(n => n.Name == nutrientName);
            return nutrient != null ? (int)nutrient.Amount : 0;
        }

        private string CalculateDifficulty(int readyInMinutes)
        {
            if (readyInMinutes <= 30) return "Easy";
            if (readyInMinutes <= 60) return "Medium";
            return "Hard";
        }

        private string CleanHtmlTags(string html)
        {
            if (string.IsNullOrEmpty(html)) return "";
            return System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", " ")
                .Replace("&nbsp;", " ")
                .Replace("&amp;", "&")
                .Replace("&lt;", "<")
                .Replace("&gt;", ">")
                .Trim();
        }
    }

    #region Spoonacular API response models

    public class SpoonacularSearchResponse
    {
        public List<SpoonacularRecipe> Results { get; set; }
        public int Offset { get; set; }
        public int Number { get; set; }
        public int TotalResults { get; set; }
    }

    public class SpoonacularRecipe
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public string ImageType { get; set; }
        public string Summary { get; set; }
        public int ReadyInMinutes { get; set; }
        public int Servings { get; set; }
        public bool Vegetarian { get; set; }
        public bool Vegan { get; set; }
        public bool GlutenFree { get; set; }
        public bool DairyFree { get; set; }
        public List<string> Diets { get; set; }
        public SpoonacularNutrition Nutrition { get; set; }
    }

    public class SpoonacularNutrition
    {
        public List<SpoonacularNutrient> Nutrients { get; set; }
    }

    public class SpoonacularNutrient
    {
        public string Name { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }
    }

    public class SpoonacularRecipeDetail
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public string Summary { get; set; }
        public int ReadyInMinutes { get; set; }
        public int Servings { get; set; }
        public string SourceUrl { get; set; }
        public bool Vegetarian { get; set; }
        public bool Vegan { get; set; }
        public bool GlutenFree { get; set; }
        public bool DairyFree { get; set; }
        public List<string> Diets { get; set; }
        public List<SpoonacularIngredient> ExtendedIngredients { get; set; }
        public List<SpoonacularInstructionSet> AnalyzedInstructions { get; set; }
        public SpoonacularNutritionDetail Nutrition { get; set; }
    }

    public class SpoonacularIngredient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }
        public string Image { get; set; }
    }

    public class SpoonacularInstructionSet
    {
        public string Name { get; set; }
        public List<SpoonacularStep> Steps { get; set; }
    }

    public class SpoonacularStep
    {
        public int Number { get; set; }
        public string Step { get; set; }
    }

    public class SpoonacularNutritionDetail
    {
        public List<SpoonacularNutrient> Nutrients { get; set; }
    }

    #endregion
}
