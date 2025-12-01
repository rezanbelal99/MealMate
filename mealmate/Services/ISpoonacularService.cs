using mealmate.ViewModels;

namespace mealmate.Services
{
    public interface ISpoonacularService
    {
        Task<RecipesViewModel> SearchRecipesAsync(RecipeFilterViewModel filters, int offset = 0, int number = 12);
        Task<RecipeDetailViewModel> GetRecipeDetailsAsync(int recipeId);
        Task<List<SpoonacularRecipeDetail>> GetRecipesInformationBulkAsync(List<int> recipeIds);

    }
}
